# eShopOnWeb CI/CD

Nuestro equipo integra la tienda de los laboratorios con un pipeline CI/CD completo.

## Índice
1. [Equipo](#equipo)
2. [Propósito y funcionalidades](#propósito-y-funcionalidades)
3. [Dominio y arquitectura](#dominio-y-arquitectura)
4. [Servicios REST y OpenAPI](#servicios-rest-y-openapi)
5. [Pipeline CI/CD](#pipeline-cicd)
6. [Ejecución y despliegue](#ejecución-y-despliegue)
7. [GitFlow, tareas y release](#gitflow-tareas-y-release)
8. [Evidencias y límites](#evidencias-y-límites)

## Equipo

Somos cinco integrantes. Distribuimos el trabajo en persistencia y despliegue, pruebas funcionales y API, calidad y regresión, rendimiento y seguridad, e integración y documentación.

- Fabian Medina Grados
- Gino Diaz Neyra
- Sebastian Hancco Tuni
- Fabian Bustamante Torres
- Andy Villanueva Valencia

## Propósito y funcionalidades
La tienda permite consultar y filtrar productos, administrar cantidades del carrito, autenticarse y generar pedidos. El área administrativa permite crear, editar y eliminar productos. La API ofrece catálogo, autenticación y administración de usuarios y roles.

```mermaid
flowchart LR
    C[Cliente]
    P[Responsable de catálogo]
    AD[Administrador]
    subgraph tienda[Tienda eShopOnWeb]
        L([Consultar y filtrar catálogo])
        B([Gestionar carrito])
        O([Confirmar pedido])
        A([Autenticarse])
        CR([Crear producto])
        ED([Editar producto])
        DL([Eliminar producto])
        UR([Gestionar usuarios y roles])
    end
    C --- L
    C --- B
    C --- O
    O -.->|Requiere| A
    P --- CR
    P --- ED
    P --- DL
    AD --- UR
```

## Dominio y arquitectura
Usamos ASP.NET Core MVC/Razor y Blazor, C#/.NET 10, Entity Framework Core, DDD y arquitectura limpia. ApplicationCore define entidades, agregados, especificaciones e interfaces. Infrastructure implementa la persistencia. Web y PublicApi coordinan la presentación y las operaciones.

```mermaid
classDiagram
 namespace Catalogo {
   class CatalogBrand
   class CatalogType
   class CatalogItem
 }
 namespace Carrito {
   class Basket
   class BasketItem
 }
 namespace Pedidos {
   class Order
   class OrderItem
   class CatalogItemOrdered
   class Address
 }
 namespace Compradores {
   class Buyer
   class PaymentMethod
 }
 CatalogBrand "1" --> "*" CatalogItem
 CatalogType "1" --> "*" CatalogItem
 Basket "1" *-- "*" BasketItem
 Order "1" *-- "*" OrderItem
 OrderItem *-- CatalogItemOrdered
 Order *-- Address
 BasketItem --> CatalogItem : CatalogItemId
 Buyer "1" *-- "*" PaymentMethod
 class Basket {
  +string BuyerId
  +AddItem()
  +RemoveEmptyItems()
 }
 class BasketItem {
  +int CatalogItemId
  +decimal UnitPrice
  +int Quantity
 }
 class CatalogItem {
  +string Name
  +decimal Price
  +int CatalogBrandId
  +int CatalogTypeId
 }
 class Order {
  +string BuyerId
  +Total()
 }
```

```mermaid
flowchart TB
    subgraph Presentacion[Presentación]
        W[Web / páginas Razor de Basket]
        API[PublicApi / CatalogItemListPagedEndpoint]
        B[BlazorAdmin / CatalogItemService]
    end
    subgraph Nucleo[ApplicationCore]
        BS[BasketService]
        OS[OrderService]
        R[IRepository]
        S[CatalogFilterSpecification]
    end
    subgraph Datos[Infrastructure]
        E[EfRepository]
        C[CatalogContext y AppIdentityDbContext]
    end
    B -->|REST y JWT| API
    W --> BS
    W --> OS
    API --> R
    API --> S
    BS --> R
    OS --> R
    E -.->|Implementa| R
    E --> C
    C --> DB[(SQLite en volumen Docker)]
```

Aplicamos inyección de dependencias, interfaces de repositorio y métodos de mapeo separados. Conservamos el ciclo TDD documentado en [Pr07](https://github.com/GinoSebastianD/proyecto-final-eshoponweb/blob/master/docs/pr07-refactoring/README.md): prueba del defecto, fallo RED, corrección GREEN y regresión. La nueva entrega añade selección de SQLite y pruebas de configuración. La prueba de integración reprodujo el rechazo de secuencias SQL Server en SQLite (RED); limitamos HiLo al proveedor SQL Server y comprobamos la persistencia (GREEN). Los dos archivos TRX conservan la evidencia; no afirmamos que todos los cambios se desarrollaron con TDD.

## Servicios REST y OpenAPI
El despliegue local publica [Swagger](http://localhost:5298/swagger/index.html) y el [JSON OpenAPI](http://localhost:5298/swagger/v1/swagger.json). El [inventario de la API](docs/proyecto-final/API.md) detalla cada operación, códigos HTTP y esquemas. Archivamos el [contrato OpenAPI verificado en Jenkins](docs/proyecto-final/openapi.json).

| Módulo | Propósito | Operaciones y parámetros | Modelos clave |
| --- | --- | --- | --- |
| Catálogo | Buscar y administrar productos y sus clasificaciones | `GET /api/catalog-items` con `pageSize`, `pageIndex`, `catalogBrandId` y `catalogTypeId`. `GET` y `DELETE /api/catalog-items/{catalogItemId}`. `POST` y `PUT /api/catalog-items` con cuerpo JSON. `GET /api/catalog-brands` y `GET /api/catalog-types`. | `CatalogItemDto`, `CatalogBrandDto`, `CatalogTypeDto` |
| Autenticación | Emitir un JWT para una identidad válida | `POST /api/authenticate` con usuario y contraseña en el cuerpo JSON. Las operaciones protegidas comprueban el encabezado `Authorization`. | `AuthenticateRequest`, `AuthenticateResponse` |
| Usuarios | Consultar y administrar identidades | `GET`, `POST` y `PUT /api/users`. `GET` y `DELETE /api/users/{userId}`. `GET /api/users/name/{userName}`. | `UserDto`, `CreateUserRequest`, `UpdateUserRequest` |
| Roles y membresías | Controlar roles y usuarios asociados | `GET`, `POST` y `PUT /api/roles`. `GET` y `DELETE /api/roles/{roleId}`. `GET` y `PUT /api/users/{userId}/roles`. `GET /api/roles/{roleName}/members`. `DELETE /api/roles/{roleId}/members/{userId}`. | `IdentityRole`, `SaveRolesForUserRequest` |

El carrito y el checkout se sirven mediante páginas MVC/Razor que trabajan con `Basket` y `Order`.

## Pipeline CI/CD
El [Jenkinsfile](Jenkinsfile) coordina:

1. Checkout del repositorio.
2. Preparación de .NET, Java, SonarScanner, Newman, ChromeDriver, JMeter y ZAP.
3. Inicio de SonarScanner.
4. Restauración de dependencias y compilación con .NET.
5. Pruebas unitarias xUnit/NSubstitute y cobertura OpenCover.
6. Integración de persistencia SQLite, migraciones y contratos HTTP de la tienda y la API.
7. Publicación del análisis SonarQube y verificación de Quality Gate.
8. Postman/Newman: códigos HTTP, tiempos y reglas del catálogo.
9. Selenium: cinco conjuntos funcionales, con capturas.
10. JMeter comprueba respuestas y duración con 100 usuarios y 10 iteraciones. Ejecutamos la carga por HTTPS local con un certificado temporal para reproducir el uso de la cookie segura del carrito.
11. Empaquetado Linux con `dotnet publish`.
12. Construcción de imágenes, despliegue con Docker Compose y comprobación tras reiniciar la API.
13. OWASP ZAP en modo seguro analiza solicitudes GET de la tienda y la API desplegadas. Cubre catálogo, carrito, acceso, administración y Swagger.
14. Jenkins publica los resultados JUnit, archiva los informes y actualiza el issue de seguimiento. Si falla el build, abre o actualiza su incidencia con la etiqueta `correccion`.

Jenkins consulta `master` con `pollSCM` cada dos minutos y dispara una ejecución cuando detecta un commit nuevo. Las alertas de dependencias altas o críticas, los errores de compilación, las pruebas fallidas y un Quality Gate rechazado detienen el pipeline. ZAP bloquea las alertas medias y altas. El artefacto `ci-results/<build>/index.html` enlaza los informes por etapa.

## Ejecución y despliegue
El agente local usa Windows, PowerShell 7 y Docker Engine en Ubuntu/WSL2. Configuramos las rutas con los parámetros del job. `ci/final.py` contiene las etapas reproducibles y `ci/pr07.ps1` integra Sonar y pruebas unitarias.

Para el despliegue local, `infra/final/compose.yaml` publica solamente `127.0.0.1:5297` (Web) y `127.0.0.1:5298` (API). Generamos una clave JWT y una contraseña de demostración aleatorias en `.env.final`, excluido de Git. Las imágenes ejecutan un usuario sin privilegios y comparten un volumen persistente SQLite. La API inicia primero y se verifica antes de Web. Las pruebas usan cuentas efímeras con credenciales generadas en cada ejecución.

Las pruebas funcionales, de API y de rendimiento usan instancias temporales InMemory para aislar los datos. La entrega Docker usa SQLite persistente y sirve la página observada por ZAP. Las mediciones describen una carga de laboratorio. SQLite usa `EnsureCreated` para la creación inicial del esquema. Para evolucionar el esquema en producción se requieren migraciones.

## GitFlow, tareas y release
Usamos el [repositorio grupal](https://github.com/GinoSebastianD/proyecto-final-eshoponweb) y un [tablero Kanban](https://github.com/users/GinoSebastianD/projects/5) con las etapas TO-DO, CURRENT, ITERATION, IN PROGRESS, FIX VALIDATION y DONE. Registramos cinco issues, cada uno con una lista de verificación:

- Rol 1: persistencia y Docker, issue #1.
- Rol 2: pruebas funcionales y API, issue #2.
- Rol 3: SonarQube y regresión, issue #3.
- Rol 4: rendimiento y seguridad, issue #4.
- Rol 5: integración y documentación, issue #5.

Creamos `master`, `desarrollo` y `feature/proyecto-final` en el repositorio privado. Integramos cambios de cada funcionalidad a `desarrollo` y de ahí a `master`. Cada commit de evolución debe mencionar el issue correspondiente. La release debe identificar el commit probado. La contribución individual se acredita con los commits de cada integrante.

## Evidencias y límites
El build automático **#8** de Jenkins terminó en **SUCCESS** para el commit `5f3561d12546327f1fc728136de270bedb3660e3`. Registramos el Quality Gate, las pruebas, el despliegue y el alcance de ZAP en [Resultados](docs/proyecto-final/RESULTADOS.md).

El proyecto base es [eShopOnWeb de NimblePros](https://github.com/NimblePros/eShopOnWeb), distribuido con licencia MIT. Conservamos [LICENSE](LICENSE).
