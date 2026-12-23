# MoralesLarios.FOOP / MoralesLarios.OOFP

Ecosistema modular de librerías .NET construido alrededor de `MlResult<T>` y del tratamiento de errores
como datos. La solución cubre composición funcional, validación, value objects, persistencia EF Core,
servicios de aplicación, ASP.NET Core, HTTP, logging, configuración y sistema de archivos.

## Empezar aquí

1. [Arquitectura y mapa del ecosistema](docs/architecture/solution-overview.md).
2. [Documentación funcional del núcleo](src/MoralesLarios.OOFP.Core/README.md).
3. [Introducción a la programación funcional con `MlResult`](docs/reference/core/1_Intro.md).
4. [Índice de tipos y operadores](docs/reference/core/core-types/README.md).
5. [Guía de contribución](CONTRIBUTING.md).
6. [Cambios y novedades](CHANGELOG.md).

## Estructura del repositorio

| Ruta | Contenido |
|---|---|
| [`src/`](src/) | Librerías publicables. Solo contiene producción. |
| [`tests/unit/`](tests/unit/) | Pruebas unitarias por proyecto. |
| [`tests/integration/`](tests/integration/) | Pruebas de integración HTTP y EF Core. |
| [`tests/support/`](tests/support/) | Infraestructura compartida para pruebas. |
| [`samples/`](samples/) | Aplicaciones y muestras ejecutables. |
| [`benchmarks/`](benchmarks/) | Medición de rendimiento. |
| [`eng/scripts/`](eng/scripts/) | Automatización de build, tests y comprobaciones. |
| [`eng/tools/`](eng/tools/) | Herramientas internas `MlDoc` y `MlRename`. |
| [`docs/`](docs/) | Referencia, arquitectura, auditorías, roadmap y migraciones. |
| [`.github/prompts/`](.github/prompts/) | Prompts operativos de Copilot y migración. |
| [`artifacts/`](artifacts/) | Salidas locales y de CI; no se versiona. |

La solución principal es [`MoralesLarios.OOFP.sln`](MoralesLarios.OOFP.sln), en la raíz del repositorio.

## Librerías

### Núcleo y dominio

| Proyecto | Finalidad |
|---|---|
| [`MoralesLarios.OOFP.Core`](src/MoralesLarios.OOFP.Core/) | `MlResult<T>`, errores estructurados, `EnsureFp` y operadores funcionales. |
| [`MoralesLarios.OOFP.Shared`](src/MoralesLarios.OOFP.Shared/) | Contratos compartidos y paginación sin dependencias de proyecto. |
| [`MoralesLarios.OOFP.ValueObjects`](src/MoralesLarios.OOFP.ValueObjects/) | Value objects tipados y autovalidados. |
| [`MoralesLarios.OOFP.ValueObjects.FileSystem`](src/MoralesLarios.OOFP.ValueObjects.FileSystem/) | Value objects para rutas, ficheros y directorios. |
| [`MoralesLarios.OOFP.Validation`](src/MoralesLarios.OOFP.Validation/) | Contratos comunes de validación funcional. |
| [`MoralesLarios.OOFP.Validation.DataAnnotations`](src/MoralesLarios.OOFP.Validation.DataAnnotations/) | Validación mediante DataAnnotations. |
| [`MoralesLarios.OOFP.Validation.FluentValidation`](src/MoralesLarios.OOFP.Validation.FluentValidation/) | Validación mediante FluentValidation. |

### Infraestructura

| Proyecto | Finalidad |
|---|---|
| [`MoralesLarios.OOFP.FileSystem`](src/MoralesLarios.OOFP.FileSystem/) | Operaciones de ficheros y directorios con resultados explícitos. |
| [`MoralesLarios.OOFP.Configuration`](src/MoralesLarios.OOFP.Configuration/) | Lectura segura de configuración. |
| [`MoralesLarios.OOFP.Logging`](src/MoralesLarios.OOFP.Logging/) | Registro encadenable sobre `MlResult<T>`. |
| [`MoralesLarios.OOFP.EntityFrameworkCore`](src/MoralesLarios.OOFP.EntityFrameworkCore/) | Repositorios funcionales y OOP sobre EF Core. |

### Servicios y entrega

| Proyecto | Finalidad |
|---|---|
| [`MoralesLarios.OOFP.Application`](src/MoralesLarios.OOFP.Application/) | Servicios de aplicación y orquestación. |
| [`MoralesLarios.OOFP.AspNetCore.Results`](src/MoralesLarios.OOFP.AspNetCore.Results/) | Conversión de `MlResult<T>` a respuestas HTTP. |
| [`MoralesLarios.OOFP.AspNetCore.Controllers`](src/MoralesLarios.OOFP.AspNetCore.Controllers/) | Controladores REST genéricos. |
| [`MoralesLarios.OOFP.AspNetCore.Controllers.OutputCaching`](src/MoralesLarios.OOFP.AspNetCore.Controllers.OutputCaching/) | Controladores con caché de salida. |
| [`MoralesLarios.OOFP.Http`](src/MoralesLarios.OOFP.Http/) | Clientes HTTP tipados y traducción de fallos de red. |

## Idea central

`MlResult<T>` representa de forma explícita el éxito o el fallo. Las familias `Bind*`, `Map*`, `Match*`,
`Tap*`, `Try*` y sus variantes `*Async` permiten componer operaciones sin propagar excepciones como flujo
normal de control. Los errores conservan su contexto mediante `MlErrorDetails`.

La referencia detallada está organizada por concepto:

- [Precondiciones `EnsureFp`](docs/reference/core/EnsureFp/EnsureFp.md)
- [Operaciones `Bind`](docs/reference/core/Bind/3_Bind.md)
- [Operaciones `Map`](docs/reference/core/Map/1_Map.md)
- [Operaciones `Match`](docs/reference/core/Match/1_Match.md)
- [Operaciones `Tap`](docs/reference/core/Tap/1_Tap.md)
- [Operaciones combinadas](docs/reference/core/Several/4_CombineAll.md)
- [Transformaciones](docs/reference/core/Transformations/Transformations.md)

## Compilar y probar

Desde la raíz:

```powershell
dotnet restore MoralesLarios.OOFP.sln
dotnet build MoralesLarios.OOFP.sln -c Release --no-incremental
dotnet test MoralesLarios.OOFP.sln -c Release --no-build
```

Las salidas locales se escriben bajo `artifacts/`, que no se versiona. Las comprobaciones del repositorio
están en [eng/scripts](eng/scripts/) y se ejecutan también en [CI](.github/workflows/ci.yml).

## Documentación y planificación

- [Índice documental](docs/README.md)
- [Auditorías de proyectos](docs/engineering/audits/)
- [Roadmap 2.0.0](docs/engineering/roadmap/2.0.0/)
- [Registro de renombrados 2.0.0](docs/migrations/2.0.0/Renombrados-v2.0.0.md)
- [Prompt de migración 1.x a 2.x](.github/prompts/oofp-upgrade-2.prompt.md)

## Compatibilidad

El SDK fijado por [`global.json`](global.json) es la fuente de verdad para compilar este repositorio.
Consulta el target framework efectivo de cada paquete en su `.csproj`.

## Licencia

Este proyecto se distribuye bajo [Apache License 2.0](LICENSE).
