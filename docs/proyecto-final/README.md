# eShopOnWeb - Proyecto final de Ingeniería de Software II

Nuestro equipo evoluciona la tienda eShopOnWeb de los laboratorios anteriores. Integramos catálogo, carrito, pedidos y administración con pruebas automáticas y entrega en contenedores. Equipo de cinco personas; omitimos los nombres en esta documentación por solicitud de la entrega.

## Índice
1. [Propósito y funcionalidades](#propósito-y-funcionalidades)
2. [Dominio y arquitectura](#dominio-y-arquitectura)
3. [Servicios REST y OpenAPI](#servicios-rest-y-openapi)
4. [Pipeline CI/CD](#pipeline-cicd)
5. [Ejecución y despliegue](#ejecución-y-despliegue)
6. [GitFlow, tareas y release](#gitflow-tareas-y-release)
7. [Evidencias y límites](#evidencias-y-límites)

## Propósito y funcionalidades
La tienda permite consultar y filtrar productos, administrar cantidades del carrito, autenticarse y generar pedidos. El área administrativa permite crear, editar y eliminar productos. La API ofrece catálogo, autenticación y administración de usuarios y roles.

```mermaid
flowchart LR
 C[Cliente] --> L([Consultar y filtrar catálogo])
 C --> B([Gestionar carrito])
 C --> O([Confirmar pedido])
 C --> A([Autenticarse])
 P[Administrador de productos] --> CR([Crear producto])
 P --> ED([Editar producto])
 P --> DL([Eliminar producto])
 AD[Administrador] --> UR([Gestionar usuarios y roles])
```

## Dominio y arquitectura
Usamos ASP.NET Core MVC/Razor y Blazor, C#/.NET 10, Entity Framework Core, DDD y arquitectura limpia. ApplicationCore define entidades, agregados, especificaciones e interfaces; Infrastructure implementa persistencia; Web y PublicApi coordinan la presentación y las operaciones. El dominio no depende de Web ni de EF Core.

```mermaid
classDiagram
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
 subgraph Presentación
 W[Web: MVC / Razor] --> D[ApplicationCore: dominio y servicios]
 API[PublicApi: FastEndpoints] --> D
 B[BlazorAdmin] -->|HTTP / JWT| API
 end
 I[Infrastructure: repositorios EF Core e identidad] --> D
 W --> I
 API --> I
 I --> DB[(SQLite compartida en volumen Docker)]
```

Aplicamos inyección de dependencias, interfaces de repositorio y métodos de mapeo separados. Conservamos el ciclo TDD documentado en [Pr07](../pr07-refactoring/README.md): prueba del defecto, fallo RED, corrección GREEN y regresión. La nueva entrega añade selección de SQLite y pruebas de configuración. La prueba de integración reprodujo el rechazo de secuencias SQL Server en SQLite (RED); limitamos HiLo al proveedor SQL Server y comprobamos la persistencia (GREEN). Los dos archivos TRX conservan la evidencia; no afirmamos que todos los cambios se desarrollaron con TDD.

## Servicios REST y OpenAPI
El contrato generado por la aplicación se conserva en `evidencias/api/openapi.json`. Swagger está disponible en `http://localhost:5298/swagger`. [Inventario de operaciones, parámetros, respuestas y esquemas](API.md).

Módulos: catálogo (productos, marcas y tipos), autenticación (JWT), usuarios, roles y membresías. Los agregados principales son Basket, Order y Buyer. Las operaciones del carrito y checkout se sirven también mediante páginas MVC/Razor, no se describen como endpoints REST inexistentes.

## Pipeline CI/CD
El [Jenkinsfile](../../Jenkinsfile) coordina:

1. Checkout del repositorio.
2. Preparación de .NET, Java, SonarScanner, Newman, ChromeDriver, JMeter y ZAP.
3. Inicio de SonarScanner.
4. Restauración de dependencias y compilación con .NET.
5. Pruebas unitarias xUnit/NSubstitute y cobertura OpenCover.
6. Integración SQLite: persistencia del catálogo al reabrir la base de datos y creación del esquema de identidad.
7. Publicación del análisis SonarQube y verificación de Quality Gate.
8. Postman/Newman: códigos HTTP, tiempos y reglas del catálogo.
9. Selenium: cinco conjuntos funcionales, con capturas.
10. JMeter: 100 usuarios y 10 iteraciones; aserciones de respuesta y duración.
11. OWASP ZAP: exploración, análisis pasivo y escaneo activo local acotado.
12. Empaquetado Linux con `dotnet publish`.
13. Construcción de imágenes, despliegue con Docker Compose y comprobación tras reiniciar la API.
14. Publicación de JUnit y archivo de evidencias, incluso si una etapa falla.

La versión de SCM usa `pollSCM` cada dos minutos: comprueba cambios y dispara una ejecución al detectar un commit nuevo; no es un webhook público. Jenkins debe permanecer encendido. Nunca se configura una puerta aprobada artificialmente: un error de compilación, pruebas o Quality Gate hace fallar la ejecución. ZAP bloquea alertas altas y conserva las medias/bajas para revisión.

## Ejecución y despliegue
El agente local usa Windows, PowerShell 7 y Docker Engine en Ubuntu/WSL2. Configuramos las rutas con los parámetros del job. `ci/final.py` contiene las etapas reproducibles y `ci/pr07.ps1` integra Sonar y pruebas unitarias.

Para el despliegue local, `infra/final/compose.yaml` publica solamente `127.0.0.1:5297` (Web) y `127.0.0.1:5298` (API). Creamos una clave JWT aleatoria en `.env.final`, excluida de Git. Las imágenes ejecutan un usuario sin privilegios y comparten un volumen persistente SQLite. API inicia primero y se verifica antes de Web. Las cuentas públicas demo se habilitan únicamente para esta demostración local.

Las pruebas funcionales/API/rendimiento/seguridad usan instancias temporales InMemory para aislar los datos. La entrega Docker usa SQLite persistente. Las mediciones de laboratorio no equivalen a capacidad de producción. SQLite usa creación inicial de esquema (`EnsureCreated`); una futura evolución del esquema requiere una estrategia de migración antes de producción.

## GitFlow, tareas y release
Planificamos cinco roles sin atribuir autoría a personas que no hicieron commits:

- Rol 1: persistencia y Docker, issue #1.
- Rol 2: pruebas funcionales y API, issue #2.
- Rol 3: SonarQube y regresión, issue #3.
- Rol 4: rendimiento y seguridad, issue #4.
- Rol 5: integración y documentación, issue #5.

Flujo previsto: `master → desarrollo → feature/proyecto-final → desarrollo → master`. Conservamos `main` y `development` de los laboratorios. Cada commit debe mencionar su issue y la release debe identificar el commit probado. El tablero previsto usa TO-DO, CURRENT, ITERATION, IN PROGRESS, FIX VALIDATION y DONE. La contribución individual debe acreditarse con commits auténticos de cada integrante; una asignación no demuestra autoría.

## Evidencias y límites
Consultamos el informe PDF, las capturas y los resultados originales en esta carpeta. Se documentan el estado real de publicación y ejecución, las alertas pendientes y el alcance de cada prueba. No incluimos credenciales privadas, tokens ni nombres de integrantes.

El proyecto base es [eShopOnWeb de NimblePros](https://github.com/NimblePros/eShopOnWeb), distribuido con licencia MIT; conservamos [LICENSE](../../LICENSE).

[Resultados verificados y archivos de entrega](RESULTADOS.md).
