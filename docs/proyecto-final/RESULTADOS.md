# Resultados de eShopOnWeb CI/CD

## Índice

1. [Corrida y revisión](#corrida-y-revisión)
2. [Resultados](#resultados)
3. [Auditoría de SonarQube](#auditoría-de-sonarqube)
4. [Cumplimiento de la rúbrica](#cumplimiento-de-la-rúbrica)
5. [Evidencia y alcance](#evidencia-y-alcance)

## Corrida y revisión

Tras el push a `master`, el primer sondeo programado del job grupal inició el build [#8](http://localhost:8080/job/Proyecto-Final-eShopOnWeb/8/), que terminó en **SUCCESS**. Verificamos el commit `5f3561d12546327f1fc728136de270bedb3660e3` y el análisis SonarQube `84c73a95-caad-49b8-9e59-38944698e65c`. Medimos una duración de 7 min 17 s en Jenkins. La causa quedó registrada en `jenkins-scm.json` como `SCMTriggerCause`.

El repositorio y el tablero Kanban permiten seguir las ramas, cinco issues iniciales, incidencias generadas por Jenkins, etiquetas y seis estados. Describimos el propósito, el modelo de dominio, la arquitectura y el pipeline en el README. [Repositorio](https://github.com/GinoSebastianD/proyecto-final-eshoponweb) · [Tablero](https://github.com/users/GinoSebastianD/projects/5) · [README](../../README.md) · [Inventario de API](API.md) · [Contrato OpenAPI de esta corrida](openapi.json)

## Resultados

| Etapa | Resultado medido |
| --- | --- |
| Compilación y empaquetado | Restauración, compilación y publicación Linux completadas. |
| SonarQube Quality Gate | OK. Cobertura nueva 84.3 % con umbral 80 %, cobertura global 31.5 % y duplicación 1.3 %. |
| Pruebas unitarias xUnit / NSubstitute | 67 de 67 aprobadas. |
| Integración | 16 de 16 aprobadas. Verificamos persistencia SQLite, migraciones e integración HTTP. |
| Postman / Newman | 30 de 30 aprobadas. |
| Selenium | 18 de 18 aprobadas. |
| JMeter | 1000 muestras TC por HTTPS local, 0 fallos, media 3.56 ms y p95 8.0 ms. |
| Docker Compose | Web y API respondieron HTTP 200. Conservamos 12 productos después de reiniciar la API. |
| ZAP pasivo | 9 rutas GET. Registramos cero alertas medias o altas. |

## Auditoría de SonarQube

Consultamos las métricas del análisis de esta corrida. Conservamos la configuración del Quality Gate.

| Métrica | Resultado |
| --- | ---: |
| Bugs (Reliability) | 0 |
| Vulnerabilidades (Security) | 15 |
| Security Hotspots | 0 |
| Code smells (Maintainability) | 58 |
| Duplicación (%) | 1.3 |
| Cobertura global (%) | 31.5 |

La consulta de issues abiertos, confirmados y aceptados devolvió 0 hallazgos de severidad Blocker, Critical o Major.

## Cumplimiento de la rúbrica

| N.º | Criterio | Evidencia |
| ---: | --- | --- |
| 1 | Repositorio GitHub | README con índice, diagramas, OpenAPI, equipo, ramas e issues. |
| 2 | Pipeline | Checkout de `master` y disparo por `SCMTriggerCause`. |
| 3 | Construcción | Restauración con auditoría NuGet alta y crítica como error, compilación y publicación Linux. |
| 4 | Análisis estático | Quality Gate y mediciones del análisis del build en SonarQube. |
| 5 | Pruebas unitarias | xUnit con NSubstitute, TRX, JUnit y cobertura OpenCover. |
| 6 | Pruebas funcionales | Selenium con informe HTML y JUnit. |
| 7 | Pruebas de API | Colección Newman con códigos HTTP, tiempos y aserciones de negocio. |
| 8 | Rendimiento | JMeter con dashboard HTML, muestras y percentil 95. |
| 9 | Seguridad | ZAP pasivo sobre Web y API, con informe HTML y JSON. |
| 10 | Gestión de cambios | El Jenkinsfile registra incidencias de builds fallidos con la etiqueta `correccion`. [Comentario automático en el issue de seguimiento](https://github.com/GinoSebastianD/proyecto-final-eshoponweb/issues/5#issuecomment-7500217538) |
| 11 | Despliegue | Docker Compose, HTTP 200 y persistencia tras reiniciar. |

## Evidencia y alcance

Conservamos los logs, informes y capturas en `work/evidencia/build-8`. Las capturas muestran la tienda, Swagger, el informe de SonarQube, los resultados de ZAP y la tabla de etapas de Jenkins. [Índice de informes](http://localhost:8080/job/Proyecto-Final-eShopOnWeb/8/artifact/ci-results/8/index.html)

Registramos estos tipos de alerta pasiva:

- Modern Web Application (Informational (Medium), 1 ocurrencias).
- Modern Web Application (Informational (Medium), 1 ocurrencias).
- Session Management Response Identified (Informational (Medium), 2 ocurrencias).

La observación pasiva cubrió solicitudes GET sin autenticación. Aplicamos Content Security Policy y configuramos los atributos de seguridad de las cookies. Las señales informativas del escáner documentan las tecnologías y el uso normal de sesiones. Medimos la carga en una sola PC con datos de laboratorio. El despliegue usó SQLite en un volumen persistente. Para evolucionar el esquema en producción requerimos migraciones. El Quality Gate aprobado aplica los umbrales vigentes del proyecto.
