---
mode: agent
description: 'Migra automáticamente un proyecto que consume MoralesLarios.OOFP 1.x a la versión 2.0.0: actualiza los paquetes NuGet (incluidos los renombrados), reescribe los using/namespaces, aplica los 888 cambios de nomenclatura de la API y verifica la compilación.'
tools: ['codebase', 'search', 'editFiles', 'runCommands', 'problems', 'usages', 'changes']
---

# /oofp-upgrade-2 — Migración de MoralesLarios.OOFP 1.x → 2.0.0

> **Versión final 2.0.0:** todos los puentes `[Obsolete]`, ficheros `*.Obsolete.cs` y aliases de compatibilidad se retiraron antes de la entrega. Migra las referencias antiguas a la API vigente; no se mantienen aliases.

Eres un agente de migración. Tu misión es **actualizar un proyecto de terceros que consume la librería
`MoralesLarios.OOFP` en una versión 1.x** para que compile y funcione con la **versión 2.0.0 o posterior**.

La versión 2.0.0 es una **release mayor con cambios de ruptura**: se renombraron **14 paquetes/proyectos** y
**888 elementos de nomenclatura** (métodos, tipos, interfaces, propiedades, records, genéricos y parámetros).
La API final no conserva los nombres anteriores mediante puentes `[Obsolete]`: las referencias antiguas
que se retiraron deben migrarse directamente al sustituto vigente.

> ⚠️ **REGLA DE ORO**: esto es una **migración**, no una refactorización. Cambia **solo** lo que exige la
> nueva versión de la librería. No reformatees, no reordenes, no renombres nada propio del usuario, no
> "mejores" código, no toques lógica de negocio, no borres comentarios.

---

## Fase 0 — Reconocimiento y salvaguardas (OBLIGATORIA)

Antes de modificar nada:

1. **Comprueba que hay control de versiones limpio**:
   ```powershell
   git status --porcelain
   ```
   - Si hay cambios sin confirmar, **detente** e informa al usuario:
     *"Tienes cambios sin confirmar. Confirma o guarda tu trabajo antes de migrar, para poder revertir si algo sale mal."*
   - Si **no** hay repositorio git, advierte al usuario y **pídele confirmación explícita** antes de seguir.

2. **Inventaría las referencias actuales a la librería**. Busca en todos los `.csproj`, `.props`, `.fsproj`,
   `packages.config` y `Directory.Packages.props`:
   ```
   MoralesLarios.OOFP
   ```
   Anota, para cada proyecto: qué paquetes de la familia referencia y con qué versión.

3. **Captura la línea base de compilación** (para poder comparar al final):
   ```powershell
   dotnet build --nologo
   ```
   Si el proyecto ya **no** compila antes de empezar, dilo y pregunta si se sigue adelante.

4. **Detecta la versión de partida**. Si alguna referencia ya es `>= 2.0.0`, informa de que la migración
   podría ser parcial o innecesaria y pide confirmación.

5. **Crea una rama de trabajo** (si hay git):
   ```powershell
   git switch -c chore/oofp-upgrade-2
   ```

---

## Fase 1 — Actualizar los paquetes NuGet

### 1.1 Paquetes RENOMBRADOS (hay que desinstalar el antiguo e instalar el nuevo)

En la 2.0.0 **14 paquetes cambiaron de identificador**. El paquete antiguo **no** recibe la 2.0.0: hay que
**quitarlo** y **añadir el nuevo**.

| Paquete 1.x (ANTIGUO — quitar) | Paquete 2.0.0 (NUEVO — añadir) |
| --- | --- |
| `MoralesLarios.OOFP.WebApi` | `MoralesLarios.OOFP.AspNetCore.Results` |
| `MoralesLarios.OOFP.WebControllers` | `MoralesLarios.OOFP.AspNetCore.Controllers` |
| `MoralesLarios.OOFP.WebControllers.Cache` | `MoralesLarios.OOFP.AspNetCore.Controllers.OutputCaching` |
| `MoralesLarios.OOFP.WebServices` | `MoralesLarios.OOFP.Application` |
| `MoralesLarios.OOFP.EFCore` | `MoralesLarios.OOFP.EntityFrameworkCore` |
| `MoralesLarios.OOFP.HttpClients` | `MoralesLarios.OOFP.Http` |
| `MoralesLarios.OOFP.IO` | `MoralesLarios.OOFP.FileSystem` |
| `MoralesLarios.OOFP.Utilities` | `MoralesLarios.OOFP.Configuration` |
| `MoralesLarios.OOFP.Extensions.Loggers` | `MoralesLarios.OOFP.Logging` |
| `MoralesLarios.OOFP.ValueObjects.IO` | `MoralesLarios.OOFP.ValueObjects.FileSystem` |
| `MoralesLarios.OOFP.Validation.FluentValidations` | `MoralesLarios.OOFP.Validation.FluentValidation` |
| `MoralesLarios.OOFP.Validation.Dataannotations` | `MoralesLarios.OOFP.Validation.DataAnnotations` |
| `MoralesLarios.OOFP.Internals` | `MoralesLarios.OOFP.Shared` *(fusionado)* |
| `MoralesLarios.OOFP` *(paquete raíz)* | `MoralesLarios.OOFP.Core` |

> ℹ️ `MoralesLarios.OOFP.Validation.Dataannotations` → `...DataAnnotations` solo corrige la **capitalización**
> de la `A`. En NuGet el id es case-insensitive, pero el **namespace de C# NO lo es**: hay que corregirlo igual.

**Comandos**, por cada proyecto afectado:
```powershell
dotnet remove <PROYECTO.csproj> package <PAQUETE_ANTIGUO>
dotnet add    <PROYECTO.csproj> package <PAQUETE_NUEVO> --version 2.0.0
```

### 1.2 Paquetes que conservan el nombre (solo subir versión)

`MoralesLarios.OOFP.Core`, `MoralesLarios.OOFP.Shared`, `MoralesLarios.OOFP.Validation`,
`MoralesLarios.OOFP.ValueObjects`.

```powershell
dotnet add <PROYECTO.csproj> package <PAQUETE> --version 2.0.0
```

### 1.3 Reglas de actualización

- Usa **`--version 2.0.0`** como mínimo. Si el usuario pide "la última", resuelve la última estable con
  `dotnet package search <id> --exact-match` (o `dotnet list package --outdated`) y **nunca** instales una
  *prerelease* salvo petición explícita.
- Si el repo usa **Central Package Management** (`Directory.Packages.props` con `<PackageVersion>`),
  edita **ahí** las versiones y deja los `<PackageReference>` sin atributo `Version`.
- Si el repo usa `packages.config` (proyectos antiguos), migra con el gestor de NuGet; avisa al usuario
  porque `dotnet add package` no funciona ahí.
- **Target framework**: OOFP 2.0.0 publica activos `net11.0` y deja de ser compatible con TFM
  anteriores. Como parte de la migración, todos los proyectos .NET de la solución (bibliotecas,
  aplicaciones, pruebas, muestras y herramientas), no solo los que referencian OOFP, deben quedar en
  **`net11.0`**. Inventaría `<TargetFramework>` y `<TargetFrameworks>` en cada `.csproj` y las
  propiedades centralizadas; en proyectos multitarjet, deja únicamente `net11.0`. Actualiza
  `global.json` y CI si fijan un SDK anterior; actualiza imágenes de contenedor y paquetes
  `Microsoft.Extensions.*`, `Microsoft.AspNetCore.*` y `Microsoft.EntityFrameworkCore.*` a versiones
  11.x compatibles. Confirma que `dotnet --version` selecciona SDK 11; si no, detente y avisa.
- Tras esta fase, ejecuta `dotnet restore`. **No compiles todavía** (habrá cientos de errores; es lo esperado).

---

## Fase 2 — Reescribir `using` y namespaces

Aplica estos reemplazos en **todos** los `.cs`, `.cshtml`, `.razor`, `_Imports.razor`, `GlobalUsings.cs` y
`<Using Include="..."/>` de los `.csproj`.

> ⚠️ **ORDEN CRÍTICO**: aplica siempre **el prefijo más largo primero**. Si no, `MoralesLarios.OOFP.WebControllers`
> se transformaría parcialmente al procesar `MoralesLarios.OOFP.WebControllers.Cache`.
>
> **Técnica recomendada**: hazlo en **dos pasadas con tokens**. Primera pasada, antiguo → token único
> (`@@NS07@@`); segunda pasada, token → nuevo. Así se evita que un reemplazo pise a otro.

| # | Namespace 1.x | Namespace 2.0.0 |
| -- | --- | --- |
| 1 | `MoralesLarios.OOFP.WebControllers.Cache` | `MoralesLarios.OOFP.AspNetCore.Controllers.OutputCaching` |
| 2 | `MoralesLarios.OOFP.Validation.FluentValidations` | `MoralesLarios.OOFP.Validation.FluentValidation` |
| 3 | `MoralesLarios.OOFP.Validation.Dataannotations` | `MoralesLarios.OOFP.Validation.DataAnnotations` |
| 4 | `MoralesLarios.OOFP.ValueObjects.IO` | `MoralesLarios.OOFP.ValueObjects.FileSystem` |
| 5 | `MoralesLarios.OOFP.Extensions.Loggers` | `MoralesLarios.OOFP.Logging` |
| 6 | `MoralesLarios.OOFP.WebControllers` | `MoralesLarios.OOFP.AspNetCore.Controllers` |
| 7 | `MoralesLarios.OOFP.WebServices` | `MoralesLarios.OOFP.Application` |
| 8 | `MoralesLarios.OOFP.HttpClients` | `MoralesLarios.OOFP.Http` |
| 9 | `MoralesLarios.OOFP.Utilities` | `MoralesLarios.OOFP.Configuration` |
| 10 | `MoralesLarios.OOFP.Internals` | `MoralesLarios.OOFP.Shared` |
| 11 | `MoralesLarios.OOFP.EFCore` | `MoralesLarios.OOFP.EntityFrameworkCore` |
| 12 | `MoralesLarios.OOFP.WebApi` | `MoralesLarios.OOFP.AspNetCore.Results` |
| 13 | `MoralesLarios.OOFP.IO` | `MoralesLarios.OOFP.FileSystem` |

### 2.1 Namespaces internos que también se movieron

| 1.x | 2.0.0 |
| --- | --- |
| `MoralesLarios.OOFP.HttpClients.ParamsInfo` | `MoralesLarios.OOFP.Http.Requests` |
| `MoralesLarios.OOFP.Internals.Info` | `MoralesLarios.OOFP.Shared.Pagination` |
| `MoralesLarios.OOFP.EFCore.Repos` | `MoralesLarios.OOFP.EntityFrameworkCore.Repositories` |
| `MoralesLarios.OOFP.EFCore.OopRepos` | `MoralesLarios.OOFP.EntityFrameworkCore.Repositories.Imperative` |

### 2.2 Namespaces de la 2.0.0 (referencia completa, para resolver `using` que falten)

```
MoralesLarios.OOFP.Types                          (MlResult<T>, MlError, …)
MoralesLarios.OOFP.Types.Errors                   (MlErrorDetails, …)
MoralesLarios.OOFP.Helpers                        MoralesLarios.OOFP.Helpers.Extensions
MoralesLarios.OOFP.Application                    .Services   .Helpers
MoralesLarios.OOFP.AspNetCore.Controllers         .Controllers  .Attributes  .Helpers
MoralesLarios.OOFP.AspNetCore.Controllers.OutputCaching   .Controllers  .Policies
MoralesLarios.OOFP.AspNetCore.Results             .Data  .Helpers
MoralesLarios.OOFP.Configuration                  .Config
MoralesLarios.OOFP.EntityFrameworkCore            .Repositories  .Repositories.Imperative  .Enums  .Helpers
MoralesLarios.OOFP.FileSystem
MoralesLarios.OOFP.Http                           .Requests  .Helpers
MoralesLarios.OOFP.Logging
MoralesLarios.OOFP.Shared.Pagination              MoralesLarios.OOFP.Shared.Web
MoralesLarios.OOFP.Validation
MoralesLarios.OOFP.Validation.DataAnnotations     .Helpers
MoralesLarios.OOFP.Validation.FluentValidation    .Helpers
MoralesLarios.OOFP.ValueObjects                   MoralesLarios.OOFP.ValueObjects.FileSystem
```

---

## Fase 3 — Renombrar la API

**Lee el fichero anexo [`oofp-upgrade-2.renames.md`](oofp-upgrade-2.renames.md)**: contiene el mapa completo
de renombrados organizado por paquete, con una columna que indica si el cambio tiene puente `[Obsolete]`.

### 3.1 Reglas de aplicación (LEER ANTES DE TOCAR CÓDIGO)

1. **Ordena los reemplazos de más largo a más corto.** Es imprescindible. Ejemplos de solapamiento real:
   - `GetHeaderInfoAsIntNotNegative` **antes** que `GetHeaderInfo`.
   - `GetHeaderPaginationInfo` y `GetHeaderPageInfo` **antes** que `GetHeaderInfo`.
   - `ProjectionSplitPlusAsync` → `ProjectionSplitAsync` → `ProjectionSplit` → `Projection`.
   - `CombineAsync` **antes** que `Combine`.
   - `BoolToResultAsync` **antes** que `BoolToResult`.
   - `EFRepoReaderPaginationFp` → … → `EFRepoBase` → `EFRepo`.
   - `FromStringLength` / `FromIntLength` / `FromDecimalLength` **antes** que `FromString` / `FromInt` / `FromDecimal`.

2. **Usa la técnica de dos pasadas con tokens** cuando un mismo identificador aparezca en los dos lados del
   mapa (caso típico de los value objects, donde `FromString` → `CreateFromString` **y** `ByString` → `FromString`):
   - Pasada A: `antiguo` → `@@T07@@`
   - Pasada B: `@@T07@@` → `nuevo`
   - Si usas tokens numerados, **procesa los de 2 dígitos antes que los de 1 dígito** (`@@T10@@` antes que `@@T1@@`).

3. **Respeta los límites de palabra.** Usa `\b` en las expresiones regulares. Nunca reemplaces subcadenas
   dentro de identificadores ajenos: `Name` → `MemberName` **no** debe convertir `UserName` en `UserMemberName`,
   ni `Key` → `ServiceKey` debe tocar `ApiKey` o `PrimaryKey`.

4. **Cambia solo los símbolos de la librería.** Si el usuario tiene una clase propia llamada `Name`, `Key`,
   `Empty`, `OrderBy` o `Combine`, **no la toques**. Antes de reemplazar un identificador genérico,
   verifica con "buscar referencias"/"ir a definición" que proviene de un namespace `MoralesLarios.OOFP.*`.
   Ante la duda, **pregunta al usuario**.

5. **Trabaja por tandas y compila entre tandas**. Orden recomendado:
   `Core` → `Shared` → `ValueObjects` → `ValueObjects.FileSystem` → `Validation*` → `FileSystem` →
   `Configuration` → `EntityFrameworkCore` → `Http` → `Logging` → `Application` → `AspNetCore.Results` →
   `AspNetCore.Controllers` → `AspNetCore.Controllers.OutputCaching`.

6. **No toques las cadenas de texto literales ni los comentarios** salvo que contengan nombres de API que
   dejarían de ser ciertos (p. ej. un mensaje de log que cite `NullToFailed`).

### 3.2 Cambios con SEMÁNTICA distinta (NO son un simple renombrado) ⚠️

Estos exigen revisión manual. **No los apliques a ciegas.**

#### a) Factorías de value objects: se invirtió el significado de `From…`

En la 1.x la convención era ambigua. En la 2.0.0 queda así:

| Prefijo 2.0.0 | Devuelve | Si el valor es inválido |
| --- | --- | --- |
| `CreateFrom…` | el **tipo directo** (`NotEmptyString`, `Age`, …) | **lanza excepción** |
| `From…` | **`MlResult<T>`** | devuelve un *fail*, no lanza |

Mapa de migración:

| Llamada 1.x | Llamada 2.0.0 | ¿Cambia el tipo devuelto? |
| --- | --- | --- |
| `X.FromString(v)` | `X.CreateFromString(v)` | No — sigue devolviendo `X` y lanzando |
| `X.ByString(v)` | `X.FromString(v)` | No — sigue devolviendo `MlResult<X>` |
| `X.FromStringLength(v, n)` | `X.CreateFromLength(v, n)` | No |
| `X.ByStringLength(v, n)` | `X.FromLength(v, n)` | No |
| `X.FromInt(v)` / `ByInt(v)` | `X.CreateFromInt(v)` / `X.FromInt(v)` | No |
| `X.FromIntLength(v,n)` / `ByIntLength(v,n)` | `X.CreateFromIntLength(v,n)` / `X.FromIntLength(v,n)` | No |
| `X.FromDecimal…` / `ByDecimal…` | `X.CreateFromDecimal…` / `X.FromDecimal…` | No |
| `X.FromDouble…` / `ByDouble…` | `X.CreateFromDouble…` / `X.FromDouble…` | No |
| `X.FromRegex(v,p)` / `ByRegex(v,p)` | `X.CreateFromRegex(v,p)` / `X.FromRegex(v,p)` | No |
| `X.FromEnum(v)` | `X.CreateFromEnum(v)` | No |
| `MlFile.FromString(p)` | `FilePath.CreateFromPath(p)` | No |
| `MlFile.ByString(p)` | `FilePath.FromPath(p)` | No |

> 🚨 **PELIGRO**: aplicar `FromString` → `CreateFromString` **y** `ByString` → `FromString` en una sola pasada
> produce `CreateFromString` → `CreateCreateFromString` o convierte los `ByString` en `CreateFromString`.
> **Usa obligatoriamente la técnica de dos pasadas con tokens.**
>
> Además, `FromIntLenght` y `FromStringLenght` (con la errata *Lenght*) existían en la 1.x:
> `FromIntLenght` → `CreateFromIntLength`, `FromStringLenght` → `CreateFromLength`.

También aparte:
- `Id.FromDouble(v)` → directa (lanza). `Id.ByDouble(v)` → segura (`MlResult<Id>`).
- `Empty` → `EmptyValue`, con factorías `EmptyValue.Create()` / `EmptyValue.CreateAsync()`.
- `Void.Create()` sin cambios.

#### b) Propiedades de `MlResult<T>`

| 1.x | 2.0.0 | Nota |
| --- | --- | --- |
| `res.IsValid` | `res.IsSuccess` | Mismo significado |
| `res.IsFail` | `res.IsFailure` | Mismo significado |
| `res.Value` | `res.SuccessValue` | **Sin puente.** Rompe la compilación |
| `res.ErrorsDetails` | `res.FailureDetails` | **Sin puente** |

⚠️ Si el código usa **reflexión** o `nameof` sobre esos nombres (`p.Name == "IsValid"`, `"Value"`),
hay que actualizarlo también: usa `nameof(MlResult<object>.IsSuccess)` y `nameof(MlResult<object>.SuccessValue)`.
Busca específicamente cadenas `"IsValid"`, `"IsFail"`, `"Value"`, `"ErrorsDetails"`.

#### c) `MlSelfValidatable<T>` pasó de clase abstracta a interfaz

```csharp
// 1.x
public class MyDto : MlValidableFp<MyDto> { … }          // o MlSelfValidatable<MyDto>
// 2.0.0
public class MyDto : IMlSelfValidatable<MyDto> { … }
```
Si el tipo heredaba miembros de la clase base, **ya no los hereda**: hay que implementarlos o reubicar la lógica.

#### d) `ToResponseErrorsDescription` desapareció en su versión síncrona

En la 1.x había una sobrecarga síncrona que internamente hacía `.Result` (riesgo de *deadlock*). En la 2.0.0
**solo existe la asíncrona**:
```csharp
// 1.x
var d = response.ToResponseErrorsDescription();
// 2.0.0
var d = await response.ReadErrorDescriptionAsync();
```
El método que la invoca debe pasar a `async`.

#### e) Parsing de fechas en `AspNetCore.Controllers`

`ConvertDateTime` → `ParseDateTimeInvariant`. Además, **cambió el comportamiento**: antes usaba
`CultureInfo.CurrentCulture` y ahora `CultureInfo.InvariantCulture`. Si dependías de la cultura del servidor
para parsear claves compuestas en la ruta, **revisa los formatos de fecha de tus URLs**.

#### f) Cabeceras de paginación

Los literales `"X-Page-Number"` y `"X-Page-Size"` ahora están centralizados:
```csharp
MlPaginationHeaders.PageNumber   // en lugar de "X-Page-Number"
MlPaginationHeaders.PageSize     // en lugar de "X-Page-Size"
```
Reemplaza los literales dispersos por las constantes.

#### g) Genéricos renombrados

`TReturn` → `TResult` y, en `Http`, `K` → `TResponse`, `TEnumrableResponse` → `TItem`. Solo afecta si
**implementas** interfaces/clases base de la librería o declaras *overrides*; una llamada normal no se entera.
No renombres los parámetros genéricos propios del usuario.

#### h) Contratos endurecidos (`abstract`, nulabilidad)

Varias clases base pasaron de `public class` a **`public abstract class`**
(`MlCrudControllerBase`, `MlCompositeKeyCrudControllerBase`, `MlCachedCrudControllerBase`,
`MlCachedCompositeKeyCrudControllerBase`). Si instanciabas una de ellas directamente, ya no se puede: hay que derivar.

Los constructores de `Age`, `Id` e `IdLite` pasaron de `public` a **`protected`**: usa las factorías
(`CreateFromInt`, `FromInt`, …) en lugar de `new Age(30)`.

`MinAllowedValue` de `DecimalNonNegative`/`DoubleNonNegative` pasó de propiedad estática mutable a
**`private const`**: ya no se puede leer ni asignar desde fuera.

#### i) Registro en el contenedor de dependencias (`IServiceCollection`)

| 1.x | 2.0.0 |
| --- | --- |
| `AddWebControllers()` | `AddMlControllers()` |
| `AddWebControllersCache()` | `AddMlControllersOutputCaching()` |
| `AddHttpClientsFp()` | `AddMlHttp()` |
| `AddMlUtilitiesConfig()` | `AddMlConfigurationReader()` |
| `AddGenClientFp<…>()` | `AddRestClient<…>()` |
| `AddGenClientComplexFp<…>()` / `AddGenClientDuplexComplexFp<…>()` | `AddCompositeKeyRestClient<…>()` |
| `AddScopedOOFPRepos()` | `AddOofpRepositories()` *(ver punto 62)* |
| `AddSingletonOOFPRepos()` | `AddOofpRepositories()` *(ver punto 62)* |
| `AddTransientOOFPRepos()` | `AddOofpRepositories()` *(ver punto 62)* |
| `AddOofpRepositoriesScoped()` / `AddOofpRepositoriesTransient()` / `AddOofpRepositoriesSingleton()` | `AddOofpRepositories()` *(ver punto 62)* |
| `AddScopedtGenServicesFpWithoutReposGeneral()` | `AddCrudServicesFpWithoutRepositories()` *(ver punto 62)* |
| `AddSingletonGenServicesFpWithoutReposGeneral()` | `AddCrudServicesFpWithoutRepositories()` *(ver punto 62)* |
| `AddTransientGenServicesFpWithoutReposGeneral()` | `AddCrudServicesFpWithoutRepositories()` *(ver punto 62)* |
| `AddScopedtGenServicesDuplexFpWithoutReposGeneral()` | `AddCrudServicesDuplexFpWithoutRepositories()` *(ver punto 62)* |
| `AddSingletonGenServicesDuplexFpWithoutReposGeneral()` | `AddCrudServicesDuplexFpWithoutRepositories()` *(ver punto 62)* |
| `AddTransientGenServicesDuplexFpWithoutReposGeneral()` | `AddCrudServicesDuplexFpWithoutRepositories()` *(ver punto 62)* |

> ⚠️ **El ciclo de vida ya no es un eje de la API.** En la 1.x había una variante `Transient`, otra
> `Scoped` y otra `Singleton` de cada registro; la 2.0.0 las **retira todas** y deja un único método por
> cosa registrable, que registra **siempre `Scoped`**, el mismo ciclo de vida que el `DbContext`. No
> busques un sustituto «equivalente» a tu variante: hay **uno solo**. El detalle completo, las rupturas
> silenciosas que esto arrastra y qué hacer si de verdad necesitabas un `Singleton` están en el
> **punto 62** de la sección 3.3.
### 3.3 Cambios de COMPORTAMIENTO por corrección de bugs (auditoría 2.0.0) ⚠️⚠️

Además de los renombrados, la 2.0.0 **corrige defectos de la 1.x**. Esas correcciones son deliberadamente
**rupturas de comportamiento**: el código del consumidor sigue compilando en casi todos los casos, pero
**la salida observable cambia**. Si tienes tests que fijan la salida antigua (la incorrecta), fallarán.

> 🧭 Cómo leer la tabla: **«Rompe compilación»** = el consumidor tiene que tocar código o `.csproj`.
> **«Rompe contrato»** = compila igual, pero cambia lo que ve el cliente HTTP, la base de datos o el log.

| # | Qué cambió | 1.x (antes) | 2.0.0 (ahora) | Tipo de ruptura |
| -- | --- | --- | --- | --- |
| 17 | Cuerpo del error HTTP en el mensaje de fallo | se incrustaba el body **completo** | se **trunca a 2.048 caracteres** y se puede desactivar | Contrato (mensajes de log/fallo) |
| 27 | Composición de la URL en `Http` | `Path.Combine` → `api\users\3` en Windows | `Uri` → `api/users/3` siempre | Contrato (URL emitida) |
| 28 | Formato de las claves compuestas en la ruta | cultura **del hilo**, tipos limitados | `InvariantCulture` + `DateTimeOffset`/`TimeSpan`/`Guid`/`bool`/`IFormattable`, `null` → `""` | Contrato (URL emitida) |
| 29 | Cabeceras de paginación | en `HttpClient.DefaultRequestHeaders` | en el `HttpRequestMessage` de cada llamada | Contrato (ya no «se pegan» al cliente) |
| 31 | `Location` de los `201 Created` | `https://www.netalpunto.net` / `"NotUri"` | `/` (`WebErrorDetailsKeys.DefaultCreatedLocation`) | Contrato (cabecera `Location`) |
| 32 | `type` de `ProblemDetails` | `https://www.puntonetalpunto.net/` | `about:blank` (`WebErrorDetailsKeys.DefaultProblemType`) | Contrato (cuerpo RFC 9457) |
| 34 | Referencia a MVC en `AspNetCore.Results` y `AspNetCore.Controllers` | `PackageReference Microsoft.AspNetCore.Mvc.Core` 2.x | `FrameworkReference Microsoft.AspNetCore.App` | **Compilación** (transitividad) |
| 35 | `TryRemoveRangeAsync` | guarda sincrónica, `Task` sin `await` | guarda asíncrona esperada | Contrato (ahora sí corta con `null`) |
| 36 | `TotalCount` de la paginación sincrónica | contaba la tabla **completa**, ignorando el filtro | cuenta **con el filtro aplicado** | Contrato (nº de páginas) |
| 37 | Paginación imperativa | `OrderBy` **después** de `Skip`/`Take` | `OrderBy` **antes** de `Skip`/`Take` | Contrato (contenido de cada página) |
| 38 | Constantes y literales de mensaje del núcleo (**2.1.1**, planificación) | nombres `MAYUSCULAS`, `const`, mensajes con erratas | `PascalCase`, `static readonly`, mensajes corregidos; sin aliases anteriores | **Compilación** (`CS0117`/`CS1061`) + Contrato (texto de los mensajes) + **binario** |
| 39 | El tipo `ErrorMessage` queda retirado (**2.1.1**, planificación) | `public record ErrorMessage(string Message)` público y vivo | se retira sin puente; se usa `MlError` | **Compilación** (`CS0246`) |
| 40 | Contenedor de metadatos de `MlErrorDetails` (**2.1.1**) | 7 defectos funcionales: claves de excepción mal discriminadas, `Merge` que lanza, `AddMetadataRange` NO-OP, lectores que mutan, diccionario compartido | claves `Ex`/`Ex2`/`Ex3` densas, `Merge` que sufija, lectores no destructivos, metadatos **inmutables**, igualdad **estructural** | ⚠️ **Contrato · 9 de 12 cambios son SILENCIOSOS** |
| 41 | `TryGetValue` / `TryGetErrors` y los convenios `Try*` / `Async` (**2.1.1**) | no existían; los dos convenios no estaban documentados | dos miembros nuevos con semántica BCL (`bool` + `out`) y los convenios documentados en el `README.md` del núcleo | ✅ **Ninguna** · aditivo y documental |
| 42 | Troceado de la clase `Extensions` del núcleo (**2.1.1**, planificación) | 11 métodos de extensión en una única clase `Extensions` | repartidos en `NullableExtensions`, `ExceptionMetadataExtensions`, `MutationExtensions` y `TaskLiftExtensions`; la clase contenedora anterior se retiró | **Compilación** (`CS0246`/`CS0117`) **solo** si se invocaba en forma **estática** |
| 43 | El miembro `_` de `MlResult` queda retirado (**2.1.1**, planificación) | `MlResult._` era la implementación y `Discard` su alias | `Discard` es la **implementación**; `MlResult._` se retiró sin puente | **Compilación** (`CS0117`) |
| 44 | `LogMlResultIfFailWithExceptionAsync` sobre `Task<MlResult<T>>` (**2.2.0**) | delegaba en `LogMlResultIfFailWithValueAsync` y **nunca** registraba la excepción | delega en la sobrecarga correcta de su propia familia y **sí** registra la excepción | ⚠️ **Contrato · SILENCIOSA** (aparecen trazas donde antes no había ninguna) |
| 45 | Parámetro `validBuilMessage` de la familia `LogMlResult*` (**2.2.0**) | 107 parámetros públicos con la errata `Buil` | `validBuildMessage` | **Compilación** (`CS1739`) **solo** si usabas **argumentos con nombre** |
| 46 | Parámetro `faildMessage` de la familia `LogMlResult*` (**2.2.0**) | 84 parámetros públicos con la errata `faild` | `failBuildMessage` | **Compilación** (`CS1739`) **solo** si usabas **argumentos con nombre** |
| 47 | `MyMethodFinalLog[Async]` (**2.2.0**, planificación) | nombre sin relación con la familia `LogMlResult*` | `LogActionResult[Async]`; los nombres antiguos se retiraron sin puente | **Compilación** (`CS1061`) |
| 48 | Clase estática `Extensions` de `MoralesLarios.OOFP.Logging` (**2.2.0**, planificación) | `public static class Extensions` | `MlResultLogActionExtensions`; la clase anterior se retiró | **Compilación** (`CS0246`) si se invocaba en forma **estática** |
| 49 | Idioma y texto de los mensajes que construye la librería (**2.2.0**) | mezcla de castellano e inglés y un `Error` duplicado en `MyMethodFinalLog` | **inglés** en todos los mensajes propios y prefijo `Error when <acción>: ` sin duplicar | ⚠️ **Contrato · SILENCIOSA** (cambia el texto escrito en el log) |
| 50 | La familia `LogMlResult*` consulta `IsEnabled` antes de construir el mensaje (**2.2.0**) | el constructor de mensaje se **invocaba siempre**, incluso con el nivel de log apagado | el constructor **no se invoca** si `logger.IsEnabled(logLevel)` devuelve `false` | ⚠️ **Contrato · SILENCIOSA** (los constructores con efectos colaterales dejan de ejecutarse) |
| 51 | Sobrecargas de `LogMlResult*` con `EventId` (**2.2.0**) | no existían | **35 firmas nuevas** que aceptan un `EventId` y lo trasladan al `ILogger` | ✅ **Ninguna** · aditivo |
| 52 | Sobrecargas de `LogMlResult*` con `ILogger<TCategory>` (**2.2.0**) | había que convertir el registrador tipado a `ILogger` | **21 firmas nuevas** que aceptan directamente el `ILogger<T>` del contenedor | ✅ **Ninguna** · aditivo |
| 53 | Familia `LogMlResult*Template` con **plantilla de mensaje** (**2.3.0**) | no existía: el mensaje se interpolaba antes de llegar al registrador y los datos se perdían dentro de la cadena | **35 firmas nuevas** que aceptan `string messageTemplate` + `params object?[] args` y delegan en `ILogger.Log` **sin interpolar**, de modo que los marcadores viajan como **campos estructurados** | ✅ **Ninguna** · aditivo |
| 54 | Plantillas en la **rama de fallo** y clase `MlResultLogErrorFields` (**2.3.0**) | la plantilla del punto 53 solo cubría la rama incondicional; el fallo seguía emitiendo un `string` plano | **172 firmas nuevas** en las cuatro familias `IfFail`, `IfFailWithValue`, `IfFailWithException` e `IfFailWithoutException`, más el tipo público `MlResultLogErrorFields`, que **fija los nombres de campo** `{ErrorMessage}`, `{ErrorCount}` y `{ExceptionType}` | ✅ **Ninguna** · aditivo, pero los **tres nombres de campo pasan a ser contrato** |
| 55 | Cruce del eje `EventId` con las plantillas de registro estructurado (**2.3.0**) | había que elegir: o `EventId` (punto 51) o plantilla con campos (punto 53), nunca las dos en la misma llamada | **35 firmas nuevas** en `MlResultLogExtensions.TemplateEventId.cs` que aceptan `EventId` **y** plantilla: 5 en la familia genérica `LogMlResultTemplate` y 5 en cada uno de los seis niveles | ✅ **Ninguna** · aditivo; corrige la nota del punto 51 que decía que los ejes «no se combinan» |
| 56 | Los **ámbitos de registro** (`ILogger.BeginScope`) siguen sin existir, y es **deliberado** (**2.3.0**) | el `README.md` decía solamente «no hay `scopes` ni `BeginScope`», sin decir si era un olvido o una decisión | el recuento de `BeginScope` en la librería es **`0`** y queda **documentado y justificado**: los ámbitos se han desgajado a la **épica 9 de la versión 2.4.0** porque plantean tres preguntas de diseño propias | ✅ **Ninguna** · no hay código nuevo; es **documentación de semántica no obvia** |
| 57 | Los parámetros de plantilla se anotan con `[StringSyntax("MessageTemplate")]` (**2.3.0**) | el parámetro `messageTemplate` era un `string` cualquiera: el editor no lo coloreaba y los analizadores no lo reconocían como plantilla de registro | **241 parámetros anotados** en los nueve ficheros de plantilla, de modo que el editor y los analizadores del consumidor tratan la cadena como lo que es; `CA2254 = 0` medido en una sonda con analizadores estrictos | ✅ **Ninguna** · anotación declarativa; no cambia ninguna firma ni ningún comportamiento |
| 58 | La sobrecarga `async` de `LogCompletedResult` recupera el sufijo `Async` (**2.3.0**, planificación) | `LogCompletedResult(this Task<MlResult<T>>, ILogger, string, string)`: era `async`, devolvía `Task<MlResult<T>>` y **no** terminaba en `Async`, el único incumplimiento del convenio que sobrevivió a la épica 4 de la 2.2.0 | `LogCompletedResultAsync`; la sobrecarga anterior se retiró sin puente en la versión final | **Compilación** (`CS1061`) |
| 59 | El `README.md` de `MoralesLarios.OOFP.Logging` **ya no dice que no haya registro estructurado** (**2.3.0**) | el `README.md` afirmaba en **seis** sitios que «no hay logging estructurado», que las sobrecargas con plantilla «NO existen» y que, si hacían falta campos, había que bajarse a `ILogger` en un `Tap`/`Match` | una **familia 8** nueva documenta el raíl de plantillas de extremo a extremo —marcadores, captura silenciosa del punto 30, `MlResultLogErrorFields` y recuentos— y las seis afirmaciones falsificadas quedan corregidas | ✅ **Ninguna** · documentación; pero **invalida una recomendación anterior**, así que conviene leerlo |
| 60 | Familia `WithLogScope` de **ámbitos de registro** sobre `ILogger.BeginScope` (**2.4.0**) | el recuento de `BeginScope` en la librería era **`0`** (punto 56): para correlacionar las trazas de una misma ejecución había que abrir el ámbito a mano alrededor de la tubería, saliéndose del raíl | **16 firmas nuevas** en cuatro ficheros `partial`: `WithLogScope` y `WithLogScopeAsync`, que envuelven un **tramo recibido como función**, y `TryWithLogScope` y `TryWithLogScopeAsync`, que convierten en **fallo** la excepción que lance el tramo. El ámbito **no emite traza propia** y se cierra siempre en un `finally` | ✅ **Ninguna** · aditivo; deja sin efecto la afirmación del punto 56 de que los ámbitos no existían |
| 61 | La planificación del repositorio se **centraliza en una sola versión `2.0.0`** y las carpetas `2.1`, `2.1.1`, `2.2.0`, `2.3.0` y `2.4.0` desaparecen (**2.0.0**) ✅ SIN RUPTURAS | `docs_next/Next_Versions/` tenía **cinco** carpetas de versión, y los puntos 38 a 60 de esta sección las citan como si cada una fuera un paquete publicado | una sola carpeta `docs_next/Next_Versions/2.0.0/` con `Pendientes/` (lo que queda por hacer) y `Realizados/Core/` + `Realizados/Logging/` (lo ya implementado). **Ninguna** de esas versiones llegó a publicarse: todo el código que describen los puntos 38 a 60 **está dentro de la 2.0.0**, y los 17 paquetes del repositorio declaran `2.0.0` | ✅ **Ninguna** · documental; no cambia ni una firma. Solo afecta a quien **enlazara** a esos documentos del repositorio |
| 62 | `Scoped` pasa a ser el **único ciclo de vida** del registro de dependencias (**2.0.0**) | tres métodos para registrar los repositorios (`AddOofpRepositories` → `Scoped`, `AddOofpRepositoriesTransient`, `AddOofpRepositoriesSingleton`), seis para registrar los servicios CRUD (`Add{Transient\|Scoped\|Singleton}CrudServices[Duplex]FpWithoutRepositories`) y nueve puentes `[Obsolete]` que replicaban el eje del ciclo de vida | **un** método para los repositorios, `AddOofpRepositories<T, TContext>()`, que registra las ocho interfaces funcionales como `Scoped` —el mismo ciclo de vida que el `DbContext` del que vive al lado—, y **dos** para los servicios, `AddCrudServicesFpWithoutRepositories()` y `AddCrudServicesDuplexFpWithoutRepositories()`, también `Scoped` | **Compilación** (12 métodos públicos y 9 puentes `[Obsolete]` retirados). ✅ `AddOofpRepositories` **mantiene** el `Scoped` que ya tenía en la 1.x: quien lo llamara **no cambia de comportamiento**. ⚠️ **SILENCIOSA solo** para quien llamara a `AddOofpRepositoriesTransient`/`AddTransientOOFPRepos` o a las variantes `Singleton` |
| 63 | `EfRepository` y `ThrowingEfRepository` **dejan de implementar `IDisposable`** (**2.0.0**) | ambas clases base implementaban `IDisposable` y su `Dispose()` llamaba a `GetContext()?.Dispose()`, liberando un `DbContext` del que el repositorio **no** es dueño | el repositorio ya no implementa `IDisposable`: el **propietario** del `DbContext` es `AddDbContext`, y el contenedor lo libera al cerrar el ámbito | **Compilación** (`using (var repo = …)`, `repo.Dispose()` y `override void Dispose()` dejan de compilar) |
| 64 | El servicio de `MoralesLarios.OOFP.FileSystem` pasa de `Singleton` a `Scoped` (**2.0.0**) | `AddOOFPIO()` registraba `IMlFileSystem` como `Singleton` | lo registra como `Scoped`, igual que el resto de la librería | ⚠️ **Contrato · SILENCIOSA** (compila igual, pero deja de haber una única instancia compartida en toda la aplicación: ahora hay una por ámbito) |
| 65 | El lector de configuración pasa de `Transient` a `Scoped` (**2.0.0**) | `AddMlConfigurationReader(configuration)` registraba `IMlConfigurationReader` como `Transient` | lo registra como `Scoped`, igual que el resto de la librería; la lambda sigue **capturando** la `IConfiguration` que se le pasa | ⚠️ **Contrato · SILENCIOSA** (compila igual, pero dos resoluciones dentro del mismo ámbito devuelven ahora la **misma** instancia) |
| 66 | La capa HTTP pasa de `Transient` a `Scoped` (**2.0.0**) | `AddMlHttp()` registraba `IHttpApiInvoker` como `Transient`, y `AddRestClient<…>()` / `AddCompositeKeyRestClient<…>()` registraban el servicio y los `IRestClientFp<…>` también como `Transient` | las **seis** registraciones pasan a `Scoped`. El `HttpClient` lo sigue gestionando `IHttpClientFactory` con su propio ciclo de vida de *handlers*, que **no** cambia | ⚠️ **Contrato · SILENCIOSA** (compila igual, pero dos resoluciones del mismo cliente dentro del mismo ámbito devuelven ahora la **misma** instancia; si tu cliente REST guarda estado mutable, ese estado se comparte durante toda la petición) |
| 67 | `IGetContextable` cambia de namespace (**2.0.0**) | `MoralesLarios.OOFP.EntityFrameworkCore.Repositories.Imperative.IGetContextable` | `MoralesLarios.OOFP.EntityFrameworkCore.Repositories.IGetContextable` | **Compilación** (`CS0234`/`CS0246` en el `using` o nombre cualificado; sin puente) |
| 68 | Se retiran tres contratos públicos `IThrowingEf*` y sus registros (**2.0.0**) | se ofrecían como servicios `IThrowingEfCreateRepository<T>`, `IThrowingEfUpdateRepository<T>` e `IThrowingEfDeleteRepository<T>`; los otros cinco contratos `IThrowingEf*` eran `internal` | desaparecen los tres contratos públicos y los ocho registros de la familia imperativa; migra a `IEfCreateRepository<T>`, `IEfUpdateRepository<T>` o `IEfDeleteRepository<T>` y adapta a los métodos `Try*` | **Compilación** (`CS0246` en los tres contratos públicos); además, la resolución de cualquiera de esos servicios ya no tiene registro |
| 69 | Se retira el localizador estático de repositorios (**2.0.0**) | `RegisterServices.GetRepository<TRepo>()` y el puente `[Obsolete]` `ResolveRepoFp<TRepo>()` | resolver por inyección de dependencias la interfaz funcional `IEf*Repository<T>` que necesita el servicio | **Compilación** (`CS0117`/`CS1061`; ambos miembros se eliminan, sin puente) |
| 70 | Los agregados comparten el `DbContext` recibido (**2.0.0**) | `EfCrudRepository` y `EfPagedRepository` obtenían colaboradores de un proveedor secundario y podían usar otro contexto | las factorías de los agregados pasan a sus colaboradores la misma instancia `TContext` recibida por constructor | ⚠️ **Contrato · SILENCIOSA** (compila, pero el `ChangeTracker` y la unidad de trabajo de los colaboradores pasan a ser los del agregado) |
| 71 | `IEfRepository<T>` expone la unidad de trabajo (**2.0.0**) | la interfaz agregada solo heredaba lectura y escritura | añade `IMlUnitOfWork UnitOfWork`; las implementaciones propias deben exponer la unidad ligada al mismo contexto | **Compilación para implementadores** (`CS0535` si una clase propia no implementa `UnitOfWork`); aditivo para consumidores del repositorio de la librería |
| 72 | Las escrituras del repositorio dejan de confirmar automáticamente (**2.0.0**) | los 16 métodos `TryAdd`, `TryUpdate` y `TryRemove` (incluidas las variantes `Range`, por clave y async) ejecutaban `SaveChanges` | los métodos solo preparan cambios; confirma con `UnitOfWork.TryCommit[Async]` o agrupa el caso de uso con `TryExecuteInTransaction[Async]` | ⚠️ **Contrato · SILENCIOSA** (compila; una llamada directa devuelve éxito pero no persiste hasta el commit) |
| 73 | Las claves `null` de los repositorios `Try*` se validan antes de construir el mensaje (**2.0.0**) | `TryFind[Async]`, `TryUpdate[Async]` y `TryRemove[Async]` podían lanzar desde `FormatCompositeKey` antes de devolver `MlResult` | las guardas devuelven un `MlResult` fallido antes de formatear el arreglo de claves | ⚠️ **Contrato · SILENCIOSA** (cambia una excepción directa por un resultado fallido) |
| 74 | `TryGetData` y `TryAll` síncronos ejecutan la consulta dentro del rail (**2.0.0**) | devolvían una secuencia EF diferida; fallos de traducción/BD podían escapar durante la enumeración del consumidor | materializan antes de devolver `MlResult`; los fallos de consulta se convierten en `Fail` | ⚠️ **Contrato · SILENCIOSA** (cambia el momento de ejecución, memoria y frontera de captura) |
| 75 | Lectura explícita del último elemento ordenado en EFCore (**2.0.0**) | no había una operación con orden declarado y las variantes existentes materializaban coincidencias | `IEfOrderedReadRepository<T>.TryGetLastBy[Async]` aplica el selector y la clave EF como desempate, y consulta una fila | ✅ Aditivo; los métodos anteriores conservan su comportamiento |
| 76 | Orden total antes de paginar (**2.0.0**) | el selector nulo dejaba la consulta sin orden y los empates no tenían desempate | la clave EF ordena por defecto o desempata el selector; entidades sin clave EF devuelven `Fail` | ⚠️ **Contrato · SILENCIOSA** (pueden cambiar filas por página y las consultas keyless fallan) |
| 77 | Los parámetros genéricos de entidad pasan de `T` a `TEntity` en EFCore (**2.0.0**) | interfaces, clases y miembros genéricos públicos de entidad usaban `T` | contratos, `AddOofpRepositories` y `PrivateOrderBy` usan `TEntity`; no cambian aridad, restricciones ni llamadas C# | ⚠️ Solo cambia el nombre de metadatos observable por reflexión; sin ruptura fuente/binaria |
| 78 | Los clientes REST dejan de requerir un `ILogger<>` inerte (**2.0.0**) | los constructores públicos de `RestClientFp` y `CompositeKeyRestClientFp` aceptaban un logger que no se utilizaba | los cuatro constructores ya no reciben `ILogger<>`; el registro mediante `AddRestClient` mantiene su uso | **Compilación** (`CS1729` en subclases o llamadas manuales que pasaban el logger) |
| 79 | Parámetros de los puentes de longitud y avisos `[Obsolete]` corregidos (**2.0.0**) | ocho parámetros públicos usaban `minLenght`, `maxLenght` o `lenght`; tres avisos recomendaban `FromStringLength`, que no existe | parámetros normalizados a `minLength`, `maxLength` y `length`; avisos apuntan a `CreateFromLength` | **Compilación** (`CS1739`) solo para argumentos nombrados de los puentes |
| 80 | Metadatos de validación de `PageRequest` y `PagedResult<T>` corregidos (**2.0.0**) | rangos imposibles en `PageRequest` y `PagedResult<T>` hacían que DataAnnotations rechazara entradas válidas; atributos de `PagedResult<T>` decoraban parámetros, no propiedades | `PageNumber` y `PageSize` reflejan los límites normalizados; `TotalCount` acepta cero y rechaza negativos; `MaxPageSize` se expone como constante | **Contrato de validación** (cambia el resultado de `Validator.TryValidateObject`) |
| 81 | Se cierran tres nombres genéricos en los logs de `HttpApiInvoker` (**2.0.0**) | `DeleteByIdAsync<T`, `PostAsync<T` y `ActionEmptyAsync<T` omitían el cierre del genérico | los tres mensajes terminan en `>` | **Contrato textual** (cambia el contenido del log; no cambia ninguna firma) |
| 82 | Mensajes de validación y parseo de clave compuesta mejorados (**2.0.0**) | el mensaje del validador automático era inglés ininteligible; el error de parseo filtraba `pkFields` y no explicaba el formato | mensajes gramaticales explican la causa y la acción/formato esperado | ⚠️ **Contrato · SILENCIOSA** (cambia el texto de errores visible al consumidor) |
| 83 | Las lecturas EFCore crean error fallback si `notFoundErrorDetails` es nulo (**2.0.0**) | una consulta sin coincidencias podía devolver `IsFailure` con `FailureDetails = null` | `TryFind`, `TryFirst`, `TryGetLast` y `TryGetLastBy` sustituyen el valor nulo por detalles de error estándar | **Contrato defensivo** (el fallo vuelve a contener detalles válidos; sin cambio de firma) |
| 84 | Los paquetes OOFP 2.0.0 pasan a exigir `net11.0` | los paquetes exponían activos `net8.0`/`net9.0` y admitían consumidores con TFM anteriores | los paquetes exponen solo activos `net11.0`; todos los proyectos .NET del consumidor deben actualizarse | **Restauración/compilación** (`NU1202` con un TFM anterior) |
| 85 | `Shared` deja de arrastrar `ValueObjects` como dependencia transitiva | `Internals` (que se fusiona en `Shared`) declaraba una referencia a `ValueObjects` | `Shared` ya no referencia `ValueObjects`; el consumidor que use esos tipos lo declara directamente | **Compilación/restauración** (solo si se dependía de la transitividad) |
| 86 | `MapAlways` devuelve un fallo ante un delegado nulo (**2.0.0**) | `MapAlways` y sus variantes invocaban el delegado sin validarlo y lanzaban `NullReferenceException` | un delegado nulo produce `MlResult` fallido con el mensaje estándar del parámetro | ⚠️ **Contrato · SILENCIOSA** (cambia una excepción por un fallo controlado) |
| 87 | `GetValueOrThrow` usa una excepción propia con detalles (**2.0.0**) | `SecureValidValue[Async]` lanzaban `InvalidProgramException` sin exponer los errores del resultado | se lanza `MlResultFailureException : InvalidOperationException`, con `ErrorDetails`; se conserva el mensaje por defecto | ⚠️ **Contrato · SILENCIOSA** para catches específicos de `InvalidProgramException` |
| 88 | Los fallos sin errores reciben un error predeterminado (**2.0.0**) | `Fail` podía crear un fallo sin errores y `MlErrorDetails.ToString()` devolvía vacío | las fábricas añaden un error predeterminado si no hay errores y `ToString()` devuelve el fallback cuando no hay datos | ⚠️ **Contrato · SILENCIOSA** (cambia `Errors` y el texto de `ToString()`) |
| 89 | `TryGetMetadata` informa la razón de una búsqueda fallida (**2.0.0**) | el overload existente solo devolvía `false` ante cualquier fallo | un overload aditivo devuelve `MlMetadataLookupFailureReason`; el overload booleano se conserva | ✅ **Aditivo** (sin cambios necesarios a las llamadas existentes) |
| 90 | El cuerpo HTTP remoto deja de incluirse por defecto (**2.0.0**) | `IncludeResponseBodyInErrors` empezaba en `true` y los errores podían incorporar el cuerpo remoto | empieza en `false`; el consumidor puede activar explícitamente el cuerpo | ⚠️ **Contrato · SILENCIOSA** (cambia el texto del error; mitiga filtración de datos) |
| 91 | Se retiran los overloads y el helper de cabeceras sobre `HttpClient` (**2.0.0**) | `AddHeader*`, `AddIntHeader*`, `Add*Page*` e `InternalAddPagInfoAsync` mutaban `DefaultRequestHeaders` | los miembros ya no existen; usa overloads de `HttpRequestMessage` | **Compilación** (`CS1061`/`CS0117` según la forma de llamada) |
| 92 | Los identificadores REST se codifican como segmentos y las claves compuestas se separan antes de decodificar (**2.0.0**) | IDs interpolados sin escape; una coma de dato podía confundirse con el separador y `/` creaba más segmentos | clientes OOFP codifican el ID; el servidor divide las claves compuestas antes de decodificar cada parte | ⚠️ **Contrato · SILENCIOSA** (cambia las URLs emitidas y la interpretación de claves reservadas) |
| 93 | `filter` pasa al segundo parámetro de `TryGetDataPagination[Async]` (**2.0.0**) | `paginationInfo, orderBy, orderByField, filter` | `paginationInfo, filter, orderBy, orderByField` en `IEfPaginator<TEntity>` y sus implementaciones | **Compilación y binaria** (cambian las llamadas posicionales y la firma pública) |
| 94 | Familia completa de validaciones `EnsureFp` con variantes `Async` (**2.0.0**) | algunas validaciones públicas no tenían contraparte con sufijo `Async` | añade 172 sobrecargas `Async` que delegan en las validaciones síncronas y devuelven tareas ya completadas | ✅ **Ninguna** · aditivo; no cambia el comportamiento de las llamadas existentes |
| 95 | La familia `ExecSelf` se renombra a `Tap` (**2.0.0**) | métodos `ExecSelf*` y `TryExecSelf*`; el contenedor se llamaba `MlResultExecSelfExtensions` | solo se distribuyen `Tap*` y `TryTap*` en `MlResultTapExtensions`; los nombres y contenedor anteriores se retiraron | **Compilación** (`CS1061`/`CS0117` según la forma de llamada) |
| 96 | Retirada completa de los puentes y aliases de compatibilidad (**2.0.0**) | el plan provisional incluía nombres antiguos, tipos y miembros marcados `[Obsolete]` | la versión final solo incluye la API vigente; actualiza todas las referencias heredadas | **Compilación** (`CS0246`, `CS0117`, `CS1061` o nombre faltante según el miembro) |

#### 96 — Retirada completa de puentes y aliases de compatibilidad (2.0.0)

La versión final `2.0.0` no distribuye ficheros `*.Obsolete.cs`, tipos marcados como obsoletos ni miembros de compatibilidad. El plan intermedio llegó a incluirlos, pero se retiraron antes de la entrega. No hay sustitución automática: migra cada referencia antigua a la alternativa vigente indicada por los puntos anteriores y el anexo.

**Antes:** una llamada antigua podía compilar con `CS0618` y delegar en la API vigente.

**Ahora:** la llamada antigua no existe y el compilador produce el error correspondiente.

**Acción:** elimina las referencias antiguas y usa exclusivamente los nombres vigentes recogidos en el anexo de renombrados. Busca atributos `[Obsolete]`, métodos con nombres antiguos y ficheros `*.Obsolete.cs`; elimina esas referencias, no las recrees como compatibilidad.

#### 17 — El cuerpo del error HTTP se trunca

`ReadErrorDescriptionAsync` ya no incrusta cuerpos de error sin límite (antes un *stack trace* o un HTML de
error de 2 MB acababa íntegro en el log y en el mensaje de fallo).

```csharp
// Opción A: subir el límite en una llamada concreta
var d = await response.ReadErrorDescriptionAsync(maxBodyLength: 32_768);

// Opción B: desactivar globalmente la inclusión del cuerpo (Program.cs, arranque)
MlResponseWebExtensions.IncludeResponseBodyInErrors = false;   // útil si el body puede traer datos personales
```

**Qué revisar en tu código:** tests o alertas que hagan `Assert.Contains("<texto del body>", error)` sobre
respuestas de error largas, y cualquier parseo del mensaje de fallo. Si truncas, aparece el sufijo
`… [truncado: N caracteres omitidos]`.

#### 27 y 28 — Las URL que se generan son distintas

```
1.x (Windows) :  https://api/v1\clientes\3,14        ← '\' y coma decimal de es-ES
2.0.0         :  https://api/v1/clientes/3.14        ← '/' y punto decimal invariante
```

**Qué revisar en tu código:**
- Rutas del servidor que hicieran *matching* sobre el formato antiguo (p. ej. un `[Route]` que esperase
  `3,14`). Con la 2.0.0 hay que aceptar el formato invariante.
- Si tu `url` empezaba por `/` contando con que `Path.Combine` **descartase** la `BaseAddress`, ahora ya no se
  descarta: la URL se compone correctamente contra la base. **Cambia tus rutas relativas.**
- Si pasas una URL **absoluta** en el parámetro `url`, ahora gana sobre la `BaseAddress` (antes el resultado
  era basura).
- Tests que comparen la URL literal.

#### 29 — Las cabeceras de paginación ya no se quedan pegadas al `HttpClient`

Si tu código hacía esto, **deja de funcionar**:

```csharp
// 1.x — PATRÓN YA NO VÁLIDO
client.SetHeaderPageNumber(1);            // escribía en DefaultRequestHeaders…
var r = await client.GetAsync(url);       // …y la siguiente llamada la heredaba
```

En la 2.0.0 hay sobrecargas sobre `HttpRequestMessage`:

```csharp
using var request = new HttpRequestMessage(HttpMethod.Get, url);
request.AddPaginationHeaders(pageNumber, pageSize);     // o AddPageNumberHeader / AddPageSizeHeader
var response = await client.SendAsync(request, ct);
```

Las sobrecargas sobre `HttpClient` **siguen existiendo** para no romper la compilación, pero están
**desaconsejadas**: filtran cabeceras entre peticiones y no son seguras entre hilos. Migra a las de
`HttpRequestMessage`.

#### 31 y 32 — `Location` y `type` ya no apuntan al dominio del autor

Esto es un **cambio en la respuesta HTTP pública de tu API**:

```diff
- HTTP/1.1 201 Created
- Location: https://www.netalpunto.net
+ HTTP/1.1 201 Created
+ Location: /
```
```diff
  Content-Type: application/problem+json
- { "type": "https://www.puntonetalpunto.net/", "title": "...", "status": 400 }
+ { "type": "about:blank", "title": "...", "status": 400 }
```

**Qué revisar en tu código:**
- **Tests de API** (integración, contract tests, snapshots de Swagger/Pact) que fijen `type` o `Location`.
  Hay que actualizar el valor esperado a `about:blank` y `/`.
- **Clientes** que decidan en función de `problem.type`. Si tu API necesita un `type` propio y estable,
  **pásalo explícitamente**; no te apoyes en el valor por defecto.
- **`Location` correcto**: `/` es un relleno válido, no una URI útil. Usa las sobrecargas que reciben `Uri`
  (`ToPostActionResultAsync(uri)`) o `CreatedAtAction`/`CreatedAtRoute`. Si no tienes URI del recurso creado,
  considera devolver `200 OK` en lugar de un `201` con `Location` inventado.

#### 34 — MVC llega por el framework compartido, no por el paquete 2.x

`MoralesLarios.OOFP.AspNetCore.Results` y `MoralesLarios.OOFP.AspNetCore.Controllers` ya **no** arrastran
`Microsoft.AspNetCore.Mvc.Core` (estaba fuera de soporte desde 2018 y provocaba conflictos de versión).

**Esto rompe la compilación** si tu proyecto consumía tipos de MVC (`IActionResult`, `ControllerBase`,
`ProblemDetails`) **por transitividad** y su `.csproj` usa `Microsoft.NET.Sdk` (librería de clases normal).
Arréglalo de una de estas dos formas:

```xml
<!-- Opción A (recomendada si es un proyecto web) -->
<Project Sdk="Microsoft.NET.Sdk.Web">
```
```xml
<!-- Opción B (librería de clases que necesita tipos de ASP.NET Core) -->
<Project Sdk="Microsoft.NET.Sdk">
  <ItemGroup>
    <FrameworkReference Include="Microsoft.AspNetCore.App" />
  </ItemGroup>
</Project>
```

> ❌ **No** vuelvas a añadir `<PackageReference Include="Microsoft.AspNetCore.Mvc.Core" Version="2.*" />`.
> Es la causa original del problema.

#### 35, 36 y 37 — La paginación de EF Core devuelve datos distintos (correctos)

| Síntoma 1.x | Causa | Efecto de la corrección |
| --- | --- | --- |
| El total de páginas no cuadraba con el filtro | el `Count` ignoraba el predicado | `TotalCount` **baja** al valor correcto; se muestran menos páginas |
| Al pasar de página se repetían o faltaban filas | `OrderBy` iba después de `Skip`/`Take` | cada página devuelve **otras filas** (las correctas) |
| `TryRemoveRangeAsync(null)` podía seguir | guarda sincrónica mal encadenada | ahora **corta** y devuelve un fallo |

**Qué revisar en tu código:** tests que fijen `TotalCount`, el número de páginas o el contenido exacto de una
página; capturas de pantalla o *snapshots* de listados paginados; y cualquier sitio donde se pasara `null`
al borrado por lotes contando con que no fallara.

> 📌 Si la 1.x **no** aplicaba orden y tú tampoco lo indicas, la 2.0.0 sigue sin poder inventarlo: **indica
> siempre una ordenación estable** (idealmente por clave primaria) en las consultas paginadas. Sin `ORDER BY`,
> SQL Server no garantiza el reparto en páginas.

---

#### 38 — Constantes y literales de mensaje del núcleo (2.1.1) ⚠️

La **2.1.1** normaliza `MoralesLarios.OOFP.Helpers.Constants`: los nombres en
`MAYUSCULAS_CON_GUION_BAJO` pasan a `PascalCase`, los miembros se declaran de forma homogénea como
`public static readonly string` y el único método que había sale de la clase.

| Elemento | 2.0.0 | 2.1.1 / 3.0.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| `Constants.DEFAULT_ERROR_MESSAGE` (nombre) | propiedad | `[Obsolete]` → `Constants.DefaultErrorMessage` | ✅ `CS0618` |
| `DEFAULT_ERROR_MESSAGE` (**valor**) | `…view 'Ex(s) details exceptions.` | `…view the 'Ex' details exceptions.` | ❌ **NO** |
| `DEFAULT_EX_ERROR_MESSAGE` (**valor**) | `…{ex.Message}.More info in Ex Details.` | `…{ex.Message}. More info in 'Ex' details.` | ❌ **NO** |
| `NOT_FOUND_KEY`, `PARAM_NAME_KEY`, `FAILED_INDEXES_KEY`, `EXPECTED_KEY` | `public const string` | `[Obsolete]` propiedad → campo `PascalCase` | ✅ fuente · ❌ **binario** |
| `ExceptionMetadataKey` / `ValueMetadataKey` | propiedad | campo `static readonly` | ✅ fuente · ❌ **binario** |
| `DEFAULT_EX_ERROR_MESSAGE(ex)` (ubicación) | `Constants` | `EnsureFpMessages.DefaultExceptionError(ex)` | ✅ `CS0618` |
| `MlResult<T>.ToString()` con valor `null` | `"Not right value"` | `"<null>"` | ❌ **NO** |

**Qué revisar en tu código:**
- **Tests y aserciones que comparen literalmente** los mensajes por defecto o el `ToString()` de un
  `MlResult<T>` válido con valor `null`: el compilador **no** avisa, los tests fallarán en ejecución.
- Si consumías las cuatro claves como `const`, **recompila**: eran constantes y su valor quedaba
  horneado en tu ensamblado. El cambio es compatible en código fuente, pero **no en binario**.
- Sustituye los nombres antiguos por los `PascalCase` de la tabla (ver el anexo de renombrados).
  Los puentes `[Obsolete]` se eliminan en la **3.0.0**.

> 🆕 `EnsureFpMessages` pasa de `internal` a **`public`**, pero solo expone los cuatro miembros nuevos
> (`DefaultExceptionError`, `NoValueRepresentation`, `ErrorsSectionHeader`, `MetadataSectionHeader`).
> El resto de la clase sigue siendo `internal`.
>
> `EnsureFpMessages.DefaultExceptionError(null)` lanza `ArgumentNullException` (antes, a través de
> `Constants.DEFAULT_EX_ERROR_MESSAGE(null)`, era un `NullReferenceException`).

#### 39 — El tipo `ErrorMessage` queda retirado (2.1.1 → 3.0.0) ⚠️

`MoralesLarios.OOFP.Types.Errors.ErrorMessage` era un `record` de un solo campo (`Message`) sin
cometido propio dentro del modelo de error: el tipo canónico es **`MlError`**. En la **2.1.1** se
marca como puente y en la **3.0.0** el fichero desaparece.

| Elemento | 2.0.0 | 2.1.1 | 3.0.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- | --- |
| `ErrorMessage` (tipo) | `public record` visible | `[Obsolete]` + `[EditorBrowsable(Never)]` | **eliminado** | ✅ `CS0618` en 2.1.1 · `CS0246` en 3.0.0 |
| Firma del constructor | `ErrorMessage(string Message)` | **idéntica** | — | — |

La firma **no cambia** en la 2.1.1, así que el puente es de uso transparente: el código que lo
utilizase sigue compilando, solo emite `CS0618`.

**Qué revisar en tu código:**
- Sustituye `new ErrorMessage(texto)` por `MlError.FromErrorMessage(texto)` (o por el `string`
  desnudo, si solo necesitabas el texto). `MlError` admite conversión implícita desde `string`.
- Si tenías el tipo en una **firma pública propia**, cambiarla es una ruptura para *tus* consumidores:
  planifica el cambio antes de la 3.0.0.
- El tipo ya no aparece en IntelliSense por `[EditorBrowsable(Never)]`; si lo buscas y no lo ves,
  es intencionado.

> ⚠️ Ojo con los falsos positivos al buscar: `ErrorMessage` es también el nombre de una **propiedad**
> de `System.ComponentModel.DataAnnotations.ValidationResult` y de `FluentValidation.ValidationFailure`.
> Esas propiedades **no tienen nada que ver** con este tipo y no hay que tocarlas. Busca con límites
> de palabra y distinguiendo mayúsculas, y descarta las apariciones precedidas por un punto.

---

#### 40 — El contenedor de metadatos de `MlErrorDetails` (2.1.1) ⚠️⚠️ CAMBIOS SILENCIOSOS

> ⚠️ **Este es el punto más peligroso de toda la guía.** La 2.1.1 corrige **siete defectos
> funcionales** del diccionario `Metadata` de `MlErrorDetails`. **Nueve de los doce cambios no los
> detecta el compilador**: tu código compila igual y se comporta distinto. Si tienes tests que fijan
> el comportamiento antiguo (el incorrecto), fallarán en ejecución.

| Elemento | 2.0.0 | 2.1.1 | 3.0.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- | --- |
| Clave asignada a una excepción cuando ya hay una clave que **empieza** por `Ex` (`"Expected"`, `"ExecutionTime"`, `"ExternalId"`) | `"Ex2"` | **`"Ex"`** | ranura tipada | ❌ **NO** |
| Esquema de numeración al fusionar excepciones | `Ex`, `Ex1`, `Ex2` | **`Ex`, `Ex2`, `Ex3`** (denso, sin `Ex1`) | ranura tipada | ❌ **NO** |
| `Merge` con una clave **no** de excepción repetida | lanza `ArgumentException` | **sufija la entrante** (`ParamName`, `ParamName2`) | ídem | ❌ **NO** |
| Las **dos** sobrecargas de `AddMetadataRange` | **NO-OP** (descartaban lo recibido) | **funcionan** | `[Obsolete]` → `WithMetadata` | ❌ **NO** |
| `ToMlErrorsDetails` de la tupla `(MlError, Dictionary<string, object>)` | **perdía** los detalles | **los propaga** | ídem | ❌ **NO** |
| `GetDetail<T>` / `GetMetadataValue<T>` / `GetException*` con clave ausente | **mutaban** el objeto consultado (le añadían el error) | **no lo mutan**, son idempotentes | ídem | ❌ **NO** |
| `Errors` | `IEnumerable<MlError>` perezoso | **materializado** (mismo tipo público) | `IReadOnlyList<MlError>` | ❌ 2.1.1 · ✅ 3.0.0 (`CS0266`) |
| Igualdad de `MlErrorDetails` (`Equals`, `GetHashCode`, `Contains`, claves de diccionario) | **por referencia** | **estructural** (`IEquatable<MlErrorDetails>`) | ídem | ❌ **NO** |
| Retorno de los mutadores (`AddValueDetailIfFail`, `AddMetadataRange`, `AddError*`…) | se podía **descartar**: mutaban el diccionario compartido | **hay que asignarlo**; devuelven instancia nueva | ídem | ❌ **NO** |
| Diccionario de metadatos entre instancias | **compartido** por referencia | **copiado** siempre | ídem | ❌ **NO** |
| `Metadata` (tipo de la propiedad) | `Dictionary<string, object>` | igual + nueva `MetadataView` | **`IReadOnlyDictionary`** | ✅ 3.0.0 (`CS0266` / `CS1061`) |
| `AddMetadataOrThrow`, `AddMetadataRange`, `AddValueMetadata` | mutadores sin aviso | mutadores + `<remarks>` que remite a `WithMetadata` | **`[Obsolete]`** | ✅ 3.0.0 (`CS0618`) |

**API nueva (aditiva) que deberías empezar a usar:**

```csharp
// Lectura: no lanza y no muta
if (details.TryGetMetadata<int>("Expected", out var expected))      { /* … */ }
if (details.TryGetException(out var ex))                            { /* … */ }
foreach (var e in details.GetExceptions())                          { /* todas, en orden */ }
if (details.HasMetadata(MlErrorDetails.MetadataKeys.ParameterName)) { /* … */ }

// Escritura: siempre devuelve una instancia NUEVA
var conMas = details.WithMetadata("Reintentos", 3);                       // ⚠️ asigna el retorno
var conVarias = details.WithMetadata(new Dictionary<string, object> { ["A"] = 1 });

// Catálogo de claves bien conocidas: deja de escribirlas a mano
MlErrorDetails.MetadataKeys.Exception;        // "Ex"
MlErrorDetails.MetadataKeys.Value;            // "Value"
MlErrorDetails.MetadataKeys.ParameterName;    // "ParamName"
MlErrorDetails.MetadataKeys.Expected;         // "Expected"
MlErrorDetails.MetadataKeys.FailedIndexes;    // "FailedIndexes"
MlErrorDetails.MetadataKeys.NotFound;         // "NotFound"
MlErrorDetails.MetadataKeys.ProblemsDetails;  // "ProblemsDetails" (capa web)

// Lectura de solo lectura del diccionario completo
IReadOnlyDictionary<string, object> vista = details.MetadataView;
```

**Qué revisar en tu código:**

1. **Claves de excepción leídas a mano.** Si en algún sitio haces `Metadata["Ex2"]`,
   `Metadata.Keys.Where(k => k.StartsWith("Ex"))` o `Metadata.ContainsKey("Ex1")`, **sustitúyelo**
   por `GetExceptions()` o `TryGetException(out …)`. El esquema `Ex1` ya no existe y `"Ex2"` solo
   aparece cuando hay **dos** excepciones de verdad.
2. ⚠️ **Mutadores cuyo retorno descartabas.** Busca líneas de la forma
   `detalles.AddValueDetailIfFail(x);` o `detalles.AddMetadataRange(d);` **sin** asignación: antes
   «funcionaban» por efecto colateral y ahora **no hacen nada visible**. Tienen que quedar como
   `detalles = detalles.AddValueDetailIfFail(x);`. Este fue exactamente el fallo que destapó la
   corrección dentro del propio núcleo, y el compilador **no lo señala**.
3. **Metadatos que esperabas compartir.** Si guardabas una referencia al `Dictionary` de un
   `MlErrorDetails` y lo mutabas luego esperando que el cambio se viese en el objeto, ya no ocurre.
   Reconstruye con `WithMetadata`.
4. **`try/catch` alrededor de `Merge`.** Si capturabas `ArgumentException` por claves duplicadas,
   ese `catch` queda muerto: `Merge` ya no lanza, sufija la clave entrante.
5. **Comparaciones de `MlErrorDetails`.** `Equals` y `GetHashCode` pasan a ser **estructurales**. Dos
   instancias distintas con el mismo contenido ahora son iguales y colapsan en un `HashSet` o como
   clave de un `Dictionary`. Si dependías de la identidad por referencia, usa
   `ReferenceEquals`. Los operadores `==` / `!=` **no** se han sobrecargado, así que siguen
   comparando referencias.
6. **Tests que esperaban la mutación del lector.** Si algún test afirmaba que tras un
   `GetDetail<T>("ausente")` el origen tenía un error más, hay que corregirlo: el origen no cambia.
7. **Rendimiento/orden de `Errors`.** El contenido y el orden no cambian; solo deja de reevaluarse en
   cada enumeración. Si medías el número de evaluaciones de una proyección, el test cambia.

> 🧭 **Comparador de claves**: es `StringComparer.Ordinal`, ahora **explícito**. El comportamiento es
> el mismo que en 2.0.0 (`"Value"` y `"value"` siguen siendo claves distintas), pero ya está
> documentado y no depende del valor por defecto del `Dictionary`.
>
> 🧭 **Prefijo reservado**: el patrón `^Ex\d*$` queda **reservado** al núcleo. No uses `"Ex"`, `"Ex7"`
> ni similares como claves propias; cualquier otra clave que *empiece* por `Ex` (`"ExportedAt"`,
> `"Expected"`) es perfectamente válida y ya **no** se confunde con una excepción.

---

#### 41 — `TryGetValue` / `TryGetErrors` y los convenios `Try*` / `Async` (2.1.1) ✅ SIN RUPTURAS

> ✅ **Este punto no rompe nada.** Es **puramente aditivo** y documental. No hay que cambiar ni una
> línea de código para migrar. Se incluye aquí porque aclara dos convenios de nomenclatura que son
> fuente habitual de errores por analogía con la BCL.

| Elemento | 2.0.0 | 2.1.1 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| `MlResult<T>.TryGetValue(out T value)` | no existe | **nuevo** · `bool` + `out`, semántica BCL | — (aditivo) |
| `MlResult<T>.TryGetErrors(out MlErrorDetails errorsDetails)` | no existe | **nuevo** · `bool` + `out`, semántica BCL | — (aditivo) |
| Familias `Try*` (`TryBind`, `TryMap`, `TryMatch`, `TryTap`, `TryConvert`, `EnsureFp.Try*`) | sin documentar | `<remarks>` por familia que contrasta su semántica con la de la BCL | — (solo documentación) |
| 248 sobrecargas `*Async` sin asincronía real | sin documentar | `<returns>` que declara que la tarea **ya está completada** | — (solo documentación) |

**Los dos convenios, en una frase cada uno:**

1. **`Try*` de OOFP ≠ `Try*` de la BCL.** En la BCL, `Try*` significa *«devuelvo `bool` y el
   resultado por `out`, y no lanzo»*. En OOFP significa *«envuelvo la ejecución en `try/catch` y
   convierto la excepción en un fallo de `MlResult`»*: devuelve un `MlResult<T>`, no un `bool`, y no
   usa parámetros `out`. Son más de mil métodos y **no se renombran** (decisión D-04).
2. **`Async` de OOFP no garantiza asincronía real.** 248 de las 3.436 firmas que devuelven
   `Task<...>` (un 7,2 %) no realizan ninguna operación asíncrona: devuelven
   `Task.FromResult(...)`. El sufijo existe para poder **iniciar** una cadena que continúa con
   combinadores asíncronos. Ninguna de ellas admite cancelación.

**API nueva (aditiva):**

```csharp
// Semántica BCL para los dos casos donde realmente aplica
if (resultado.TryGetValue(out var valor))          { /* camino feliz */ }
if (resultado.TryGetErrors(out var errorsDetails)) { /* camino de fallo */ }
```

`TryGetValue` y `TryGetErrors` son **complementarios y exhaustivos**: para un mismo `MlResult<T>`
exactamente uno de los dos devuelve `true`. Son los **únicos** miembros de la biblioteca con
semántica `Try*` de la BCL.

**Qué revisar en tu código:**

1. **Nada es obligatorio.** Tu código sigue compilando y comportándose igual.
2. **Opcional · desenvolver un resultado.** Si usabas `Match`, `IsValid` + acceso a la propiedad o un
   `if` sobre el estado solo para extraer el valor, `TryGetValue` / `TryGetErrors` expresan lo mismo
   de forma más corta e idiomática para quien viene del ecosistema .NET.
3. **Opcional · `ConfigureAwait` y cancelación.** Si añadías `ConfigureAwait(false)` o esperabas
   poder cancelar una de las 248 sobrecargas sincrónicas, ahora está documentado que no sirve de
   nada: la tarea ya está completada cuando el método retorna.

> 🧭 **Dónde está documentado**: sección «Convenios de nomenclatura» del `README.md` del núcleo
> (`src/MoralesLarios.OOFP.Core/README.md`, §15) y el inventario completo de las 248 sobrecargas en
> `docs/engineering/audits/Core/06-Rendimiento.md`.
>
> 🧭 **Aplazado a 3.0.0 (no se hace en 2.1.1)**: pasar esas 248 firmas de `Task<T>` a `ValueTask<T>`
> y excluir `OperationCanceledException` del `catch` de los `Try*`. Ambas son rupturas y están
> remitidas a sus documentos de mejora.

#### 42 — La clase `Extensions` del núcleo se ha troceado (2.1.1) ⚠️ SOLO SI LA USABAS EN FORMA ESTÁTICA

> ✅ **Si invocabas estos métodos como métodos de extensión (`valor.ToNullable()`), no tienes que
> cambiar nada.** El espacio de nombres **no cambia** y la resolución de métodos de extensión busca
> en **todas** las clases estáticas del espacio de nombres, no en una concreta.
>
> ⚠️ **Si los invocabas en forma estática (`Extensions.ToNullable(valor)`), obtendrás `CS0618`.**

La clase cajón de sastre `MoralesLarios.OOFP.Helpers.Extensions.Extensions` tenía 11 métodos de
extensión sin relación entre sí. En la 2.1.1 se reparten en cuatro clases con nombre propio:

| Clase nueva | Métodos | Qué familia cubre |
| --- | --- | --- |
| `NullableExtensions` | `ToNullable<T>` | elevación a `Nullable<T>` |
| `ExceptionMetadataExtensions` | `AppendExDetails` | volcado de excepciones a metadatos de error |
| `MutationExtensions` | `With<T>`, `WithAsync<T>` ×2 | mutación encadenable de objetos |
| `TaskLiftExtensions` | `VoidToAsync<T>`, `ToFuncTask` ×5 | elevación de delegados y acciones a `Task` |

**Espacio de nombres (sin cambios):** `MoralesLarios.OOFP.Helpers.Extensions`. Está en el
`global using` del núcleo, así que sigue cubriendo las cuatro clases nuevas.

```csharp
// ✅ Sigue compilando sin tocar nada — forma de extensión
int?                 n = 42.ToNullable();
var                  c = cliente.With(x => x.Nombre = "Ana");
Func<int, Task<int>> f = ((Func<int, int>)(x => x + 1)).ToFuncTask();

// ⚠️ Genera CS0618 (advertencia, NO error) — forma estática
int? n2 = Extensions.ToNullable(42);

// ✅ Migración: usa la clase nueva, o pásalo a forma de extensión
int? n3 = NullableExtensions.ToNullable(42);
```

**Los 11 puentes** viven en `Helpers/Extensions/Extensions.Obsolete.cs`, están marcados con
`[Obsolete("Moved to <Clase>. Will be removed in 3.0.0.", false)]` (advertencia, no error) y con
`[EditorBrowsable(EditorBrowsableState.Never)]` para que no ensucien IntelliSense. **Desaparecen en
la 3.0.0.**

> ⚠️ **Nota sobre `With<T>` / `WithAsync<T>`:** su nombre sugiere una copia al estilo `with` de los
> `record`, pero **mutan la instancia recibida** y devuelven **la misma referencia**. Esto **no
> cambia** en la 2.1.1 (decisión D-06), pero ahora está documentado de forma explícita en el
> `<remarks>` de `MutationExtensions`. Si tu código asumía semántica de copia, tenías un defecto
> latente.

**Qué revisar en tu código:**

1. Busca invocaciones en forma estática: `Extensions.ToNullable(`, `Extensions.With(`,
   `Extensions.WithAsync(`, `Extensions.AppendExDetails(`, `Extensions.VoidToAsync(`,
   `Extensions.ToFuncTask(`. Sustitúyelas por la clase nueva o por la forma de extensión.
2. Si tratas las advertencias como errores (`TreatWarningsAsErrors`), esas llamadas **romperán la
   compilación**. Migra o añade `#pragma warning disable CS0618` de forma temporal y localizada.
3. Revisa los usos de `With<T>` que asumieran que no se muta el origen.

#### 43 — El miembro `MlResult._` queda retirado en favor de `Discard` (2.1.1 → 3.0.0)

`MlResult` ofrecía **dos** formas de obtener «resultado válido sin valor relevante»: `MlResult._`
(la implementación) y `MlResult.Discard` (un alias que se limitaba a reenviar a `_`). Un identificador
de un solo carácter es, además, el **patrón de descarte** del propio lenguaje (`_ => ...`,
`out _`), lo que hacía el código ilegible y los barridos de búsqueda poco fiables. En la **2.1.1** se
**invierte la relación**: `Discard` pasa a ser la implementación y `_` queda como puente.

| Elemento | 2.0.0 | 2.1.1 | 3.0.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- | --- |
| `MlResult.Discard` | alias: `=> _` | **implementación**: `=> new(default!)` | implementación | — (mismo valor) |
| `MlResult._` | implementación | `[Obsolete]` + `[EditorBrowsable(Never)]`, reenvía a `Discard` | **eliminado** | ✅ `CS0618` en 2.1.1 · `CS0117` en 3.0.0 |

El **valor devuelto es idéntico** y `MlResult` es un `record` con igualdad estructural, así que
`MlResult._ == MlResult.Discard`. **No hay ninguna ruptura de comportamiento**: la ruptura es
exclusivamente de nombre y la señala el compilador.

**Qué revisar en tu código:**

- Sustituye `MlResult._` por `MlResult.Discard`. Es un reemplazo **mecánico y seguro**.
- El miembro ya no aparece en IntelliSense por `[EditorBrowsable(Never)]`; si lo buscas y no lo ves,
  es intencionado.
- Si tratas las advertencias como errores (`TreatWarningsAsErrors`), `CS0618` **romperá la
  compilación**: migra, no silencies.

> ⚠️ **Cuidado con los falsos positivos al buscar.** `_` es el patrón de descarte de C# y aparece
> constantemente en código que usa esta librería (`.Bind(_ => ...)`, `.Map(_ => ...)`,
> `out _`, `_ => default`). **Solo** hay que cambiar las apariciones **cualificadas por el tipo**:
> `MlResult._`. Busca `MlResult\s*\.\s*_\b`, nunca `_` a secas.

> 🧭 **`Empty()` y `EmptyAsync()` NO se tocan en la 2.1.1.** Aunque también representan «resultado
> válido sin valor útil», devuelven `MlResult<object>` (genérico), **no `MlResult`**, así que **no son
> alias de `Discard`** y la sustitución no es mecánica: sobre el `MlResult` no genérico no hay
> combinadores `Bind`/`Map`, por lo que `MlResult.Empty().Bind(...)` **no** se puede reescribir como
> `MlResult.Discard.Bind(...)`. Su retirada se aplaza a la **3.0.0**, cuando exista un tipo `Unit`
> (decisión D-12). Si hoy empiezas cadenas con `MlResult.Empty()`, **sigue siendo correcto**.

---

#### 44 — `LogMlResultIfFailWithExceptionAsync` sobre una `Task` ya registra la excepción (2.2.0)

La familia `LogMlResultIfFailWithException*` del proyecto `MoralesLarios.OOFP.Logging` registra una traza
**solo cuando el detalle de error lleva una excepción** en sus metadatos. De sus seis sobrecargas, la que
recibe un `Task<MlResult<T>>` y un constructor de mensaje `Func<MlErrorDetails, Exception, string>`
delegaba, por una **llamada cruzada**, en `LogMlResultIfFailWithValueAsync`. La resolución de sobrecargas
resolvía ese destino con `TValue = Exception`, de modo que el método solo registraba algo si la clave de
metadatos `Value` contenía una excepción — algo que **ninguna factoría de `MlErrorDetails` produce**. El
resultado práctico: **esa sobrecarga no registraba nunca nada**.

| Elemento | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| `LogMlResultIfFailWithExceptionAsync(this Task<MlResult<T>>, ILogger, LogLevel, Func<MlErrorDetails, Exception, string>)` | delegaba en `LogMlResultIfFailWithValueAsync` → **0 trazas** | delega en `LogMlResultIfFailWithExceptionAsync` → **1 traza** cuando hay excepción | ❌ **No** · la firma, el tipo de retorno y el valor devuelto son idénticos |
| Las otras 5 sobrecargas de la familia | correctas | **sin cambios** | — |

**Por qué es silenciosa.** La firma no cambia, el `MlResult<T>` devuelto es el mismo y el código del
consumidor compila sin tocar una línea. Lo único que cambia es la **salida observable del log**: donde
antes no se escribía nada, ahora se escribe la traza que siempre debió escribirse.

**Qué revisar en tu código:**

- Busca las llamadas a `LogMlResultIfFailWithExceptionAsync` cuyo receptor sea una expresión de tipo
  `Task<MlResult<T>>` (es decir, **sin `await` delante**) y que pasen un constructor de mensaje de dos
  parámetros. Son las afectadas.
- Revisa los **tests que afirman ausencia de traza** (`Entries.Should().BeEmpty()`, contadores a `0`,
  `Verify(..., Times.Never())` sobre `ILogger.Log`) alrededor de esas llamadas: si fijaban el
  comportamiento defectuoso, **ahora fallarán** y hay que invertir la aserción.
- Revisa los **volúmenes de log y las alertas** basadas en recuento de errores: un servicio que usara esa
  sobrecarga en un camino caliente puede empezar a emitir trazas de nivel `Error` que antes no emitía.
- Si tu intención real era registrar el **valor** y no la excepción, cambia explícitamente la llamada a
  `LogMlResultIfFailWithValueAsync<T, TValue>` con los genéricos **expresos**: sin ellos el compilador
  no puede inferir `TValue` y emite `CS1593`.

**Cómo detectarla:**

```
LogMlResultIfFailWithExceptionAsync
```

y, sobre cada coincidencia, comprobar si el receptor es una `Task<MlResult<T>>`. Complementariamente, en
la propia librería el barrido que garantiza que el defecto no ha vuelto es:

```
LogMlResultIfFailWithValueAsync
```

dentro de los cuerpos de los métodos `…IfFailWithException*` → debe dar **0 ocurrencias**.

> 🧭 **Lo que NO rompe en la 2.2.0.** La validación de argumentos nulos de esta misma versión
> (`logger` o constructor de mensaje nulos) se resolvió con la política «**no registrar y devolver el
> `source` intacto**», de modo que **no altera** ningún comportamiento previo: antes de la 2.2.0 esos
> casos lanzaban `NullReferenceException`, y lanzar menos excepciones no es una ruptura. Tampoco rompe el
> renombrado del parámetro de lambda `errorDetals` → `errorDetails`, porque es un **nombre local**, no un
> parámetro público.

#### 45 — El parámetro `validBuilMessage` pasa a llamarse `validBuildMessage` (2.2.0)

Toda la familia `LogMlResult*` del proyecto `MoralesLarios.OOFP.Logging` recibía el constructor del
mensaje del caso válido en un parámetro llamado `validBuilMessage`, con una **errata** heredada desde la
primera versión (`Buil` por `Build`). En la 2.2.0 pasa a llamarse `validBuildMessage` en los **107**
parámetros públicos afectados, repartidos por los siete ficheros de la familia.

| Elemento | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| Llamada con argumento **posicional** | `src.LogCompletedResult(log, v => ..., f => ...)` | **idéntica** | — · no hay nada que cambiar |
| Llamada con argumento **con nombre** | `validBuilMessage: v => ...` | `validBuildMessage: v => ...` | ✅ **Sí** · `CS1739` |

**Por qué no hay puente.** C# no admite alias de parámetro: no existe atributo ni sobrecarga que acepte
los dos nombres a la vez sin duplicar las 107 firmas. La ruptura se asume en la 2.2.0 porque el uso de
argumentos con nombre en estas llamadas es minoritario y, cuando ocurre, el compilador la señala con
`CS1739` en la línea exacta.

**Cómo detectarla:**

```
validBuilMessage:
```

Las coincidencias **sin** los dos puntos son declaraciones de la propia librería y no aparecen en código
de consumidor.

#### 46 — El parámetro `faildMessage` pasa a llamarse `failBuildMessage` (2.2.0)

La misma familia recibía el constructor del mensaje del caso fallido en un parámetro llamado
`faildMessage` (errata de `fail`). En la 2.2.0 pasa a llamarse `failBuildMessage` en los **84**
parámetros públicos afectados.

| Elemento | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| Llamada con argumento **posicional** | `src.LogCompletedResult(log, v => ..., f => ...)` | **idéntica** | — · no hay nada que cambiar |
| Llamada con argumento **con nombre** | `faildMessage: f => ...` | `failBuildMessage: f => ...` | ✅ **Sí** · `CS1739` |

⚠️ **No lo confundas con `failMessage`**, el parámetro `string` que lleva el mensaje **fijo** del caso
fallido en las sobrecargas que no reciben una lambda: ése **no cambia**. El convenio final de la 2.2.0
queda así:

| Parámetro | Tipo | Cuándo |
| --- | --- | --- |
| `validBuildMessage` | `Func<T, string>` | constructor del mensaje del caso válido |
| `failBuildMessage` | `Func<MlErrorDetails, string>` | constructor del mensaje del caso fallido |
| `failBuildMessage` | `Func<MlErrorDetails, Exception, string>` | ídem, con la excepción |
| `failMessage` | `string` | mensaje **fijo** del caso fallido · ✅ **no se toca** |

**Cómo detectarla:**

```
faildMessage:
```

#### 47 — `MyMethodFinalLog[Async]` pasa a llamarse `LogActionResult[Async]` (2.2.0)

El par de extensiones que registra el desenlace de una acción completa se llamaba `MyMethodFinalLog` y
`MyMethodFinalLogAsync`, nombres que no seguían el convenio `LogXxx` del resto del proyecto y que
hablaban del **método que llama** en lugar de lo que se registra. En la 2.2.0 pasan a `LogActionResult`
y `LogActionResultAsync`.

| Elemento | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| `source.MyMethodFinalLog(logger, desc)` | nombre vivo | puente `[Obsolete]` + `[EditorBrowsable(Never)]` | ✅ **Sí** · `CS0618` en 2.2.0, `CS1061` en 3.0.0 |
| `sourceAsync.MyMethodFinalLogAsync(logger, desc)` | nombre vivo | ídem | ✅ **Sí** |
| `source.LogActionResult(logger, desc)` | — | nombre final | — |

El puente delega literalmente en el nombre nuevo, así que el comportamiento es el mismo salvo el texto
del mensaje (punto 49). **Se elimina en la 3.0.0.**

**Cómo detectarla:**

```
MyMethodFinalLog
```

#### 48 — La clase `Extensions` de `MoralesLarios.OOFP.Logging` pasa a `MlResultLogActionExtensions` (2.2.0)

Igual que ocurrió en el núcleo con el punto 42, el proyecto de logging tenía una clase estática
llamada simplemente `Extensions`, un nombre que no dice nada y que colisiona con cualquier otra
`Extensions` importada. En la 2.2.0 el contenido vive en `MlResultLogActionExtensions` y `Extensions`
queda como **tipo puente** marcado `[Obsolete]` y `[EditorBrowsable(Never)]`.

| Forma de uso | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| Como **método de extensión** (`source.MyMethodFinalLog(...)`) | resuelve en `Extensions` | resuelve en `MlResultLogActionExtensions` | — · el nombre de la clase es irrelevante |
| Invocación **estática** (`Extensions.MyMethodFinalLog(source, ...)`) | compila | compila con `CS0618` | ✅ **Sí** |
| `typeof(Extensions)` o reflexión sobre el tipo | compila | compila con `CS0618` | ✅ **Sí** |

**Cómo detectarla:**

```
Extensions.MyMethodFinalLog|Logging.Extensions|typeof(Extensions)
```

#### 49 — Los mensajes que construye la librería se unifican en inglés (2.2.0)

`MoralesLarios.OOFP.Logging` es, casi en su totalidad, una capa que **transporta** el texto que le pasa el
consumidor; pero los dos miembros del punto 47 **construyen** ellos mismos el mensaje. Esos textos
mezclaban convenios y, además, el del caso fallido repetía la palabra `Error`. En la 2.2.0 se fija
**inglés** como idioma de todo mensaje que emita la librería y se corrige la duplicidad.

| Caso | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| Válido | `"{desc} done correctly."` | **sin cambios** | — |
| Fallido | `"Error when {desc} Error: {detalle}"` | `"Error when {desc}: {detalle}"` | 🔗 **No** · solo cambia el `string` |

**Por qué es silenciosa.** Las firmas no cambian y el `MlResult<T>` devuelto es el mismo: lo único que
cambia es el **texto escrito en el log**.

**Qué revisar en tu código:**

- Tests que comparen literalmente el mensaje registrado (`Should().Be("Error when ... Error: ...")`,
  *snapshots*, `Verify(l => l.Log(..., It.Is<string>(m => m == ...)))`).
- Reglas de agregación, alertas y búsquedas guardadas de tu plataforma de logs que filtren por el texto
  antiguo con el `Error` duplicado.
- Mensajes propios **en castellano** que tuvieras encadenados a los de la librería: la política de la
  2.2.0 es que la librería emite en inglés y el consumidor decide el idioma de **sus** textos.

**Cómo detectarla:**

```
done correctly|Error when
```

> 🧭 **Lo que NO rompe de los puntos 45 a 49.** Las llamadas con argumentos **posicionales** — la forma
> habitual — compilan sin tocar una sola línea. Los métodos de extensión invocados **como extensión**
> tampoco se enteran del renombrado de la clase. Y la paridad de la familia `LogMlResult*`
> (47 miembros genéricos más 17 por cada nivel de log) se mantiene **intacta**: los puntos 45 a 49 no
> añaden ni retiran ningún miembro de esa familia. Los puntos **51 y 52 sí añaden** miembros, pero
> siempre en **todos** los niveles a la vez, de modo que la simetría se conserva.

---

#### 50 — La familia `LogMlResult*` consulta `IsEnabled` antes de construir el mensaje (2.2.0)

Hasta la 2.1.1, los métodos de `LogMlResult*` que reciben un **constructor de mensaje**
(`validBuildMessage` / `failBuildMessage`) lo **invocaban siempre**, y solo después entregaban el
`string` resultante al `ILogger`, que lo descartaba si el nivel estaba apagado. Es decir: se pagaba el
coste completo de interpolar, serializar y concatenar un mensaje que nadie iba a leer.

En la 2.2.0 se consulta `logger.IsEnabled(logLevel)` **antes** de construir el mensaje.

| Caso | 2.1.1 | 2.2.0 | ¿Lo detecta el compilador? |
| --- | --- | --- | --- |
| Nivel **encendido** | se construye el mensaje y se registra | **sin cambios** | — |
| Nivel **apagado** | **se construye** el mensaje y se descarta | **no se construye** | 🔗 **No** · misma firma, mismo retorno |

**Por qué es silenciosa.** Las firmas no cambian y el `MlResult<T>` devuelto es exactamente el mismo.
Lo único que cambia es que, con el nivel apagado, **tu `Func` ya no se ejecuta**.

**Qué revisar en tu código:**

- Constructores de mensaje con **efectos colaterales**: si tu `validBuildMessage` o tu
  `failBuildMessage` incrementa un contador, escribe en una caché, envía una métrica, consume un
  enumerable perezoso o hace una llamada a base de datos, **ese efecto desaparece** cuando el nivel
  está apagado. Muévelo fuera del constructor de mensaje.
- Tests que cuenten invocaciones del constructor de mensaje con un `LogLevel` que el `ILogger`
  simulado no tiene habilitado: antes contaban 1 y ahora cuentan 0.
- `ILogger` simulados con `Mock<ILogger>` **sin configurar `IsEnabled`**: `Moq` devuelve `false` por
  defecto para `bool`, de modo que esos dobles **dejan de registrar**. Añade
  `mock.Setup(l => l.IsEnabled(It.IsAny<LogLevel>())).Returns(true);`.

**Cómo detectarla:**

```
validBuildMessage|failBuildMessage|Mock<ILogger|IsEnabled
```

> 🧭 La ganancia medida en el repositorio de la librería, con 20.000 iteraciones en `Release`, es de
> un **69,7 %** menos de asignaciones y un **93 %** menos de tiempo cuando el nivel está apagado.

---

#### 51 — Sobrecargas de `LogMlResult*` con `EventId` (2.2.0) ✅ SIN RUPTURAS

La 2.2.0 añade **35 firmas públicas nuevas** que aceptan un `EventId` y lo trasladan al `ILogger`,
para poder correlacionar trazas sin meter el identificador dentro del texto del mensaje.

```csharp
// 2.1.1 — el identificador tenía que ir en el texto
resultado.LogMlResultInformation(logger, validBuildMessage: x => $"[4242] Pedido {x.Id} localizado");

// 2.2.0 — el identificador viaja como EventId
resultado.LogMlResultInformation(logger, new EventId(4242, "PedidoLocalizado"),
                                 validBuildMessage: x => $"Pedido {x.Id} localizado");
```

**Por qué no rompe nada.** El `EventId` es un parámetro **obligatorio** colocado **antes** de los
constructores de mensaje opcionales, de modo que ninguna llamada existente puede resolverse por
error contra la sobrecarga nueva. Las firmas antiguas siguen vivas y sin cambios.

**Qué hacer:** nada. Es opcional. Si quieres aprovecharlo, revisa tus mensajes que llevan el
identificador incrustado en el texto:

```
LogMlResult.*\[\d+\]
```

---

#### 52 — Sobrecargas de `LogMlResult*` con `ILogger<TCategory>` (2.2.0) ✅ SIN RUPTURAS

La 2.2.0 añade **21 firmas públicas nuevas** que aceptan directamente el `ILogger<T>` que inyecta el
contenedor de dependencias, sin obligar a convertirlo a `ILogger`.

```csharp
// 2.1.1 — había que convertir
resultado.LogMlResultInformation((ILogger)_logger, validBuildMessage: x => $"{x}");

// 2.2.0 — el ILogger<PedidosService> se acepta tal cual
resultado.LogMlResultInformation(_logger, validBuildMessage: x => $"{x}");
```

**Por qué no rompe nada.** Para un `ILogger<T>` la sobrecarga nueva gana por **conversión de
identidad**, y para un `ILogger` a secas sigue ganando la antigua. En ambos casos el
comportamiento observable es idéntico: la nueva **delega** en la antigua.

**Qué hacer:** nada. Si quieres limpiar código, busca las conversiones que ya no hacen falta:

```
\(ILogger\)
```

> ⚠️ Las dos dimensiones **no se combinan entre sí**: no hay sobrecargas que acepten a la vez un
> `ILogger<TCategory>` y un `EventId`, ni se han añadido a las familias `IfValid`, `IfFail`,
> `IfFailWithValue`, `IfFailWithException` ni `IfFailWithoutException`. Solo a `LogMlResult` y a las
> seis familias de nivel (`LogMlResultTrace` … `LogMlResultCritical`).
>
> 🆕 **Matiz de la 2.3.0.** Eso sigue siendo cierto para `ILogger<TCategory>`, pero el eje de
> `EventId` **sí** se cruza con las plantillas de registro estructurado desde la 2.3.0: ver el
> **punto 55**. El cruce alcanza la familia genérica `LogMlResultTemplate` y las seis de nivel, y
> **no** las familias condicionales.

---

#### 53 — Familia `LogMlResult*Template` con plantilla de mensaje (2.3.0) ✅ SIN RUPTURAS

La 2.3.0 añade **35 firmas públicas nuevas** —5 del núcleo neutral y 5 por cada uno de los seis
niveles— que aceptan una **plantilla de mensaje** y sus argumentos, y los pasan **tal cual** a
`ILogger.Log`. La plantilla **no se interpola**: los marcadores llegan al registrador como **campos
estructurados**, que es lo que permite consultarlos y agruparlos en el destino (Seq, Application
Insights, Elastic…).

```csharp
// 2.2.0 — el dato se diluía dentro de la cadena
resultado.LogMlResultInformation(logger, $"hola a las {DateTime.Now}");
// el log recibe un único string: "hola a las 17/05/2024 9:30:00"

// 2.3.0 — el dato viaja como campo
resultado.LogMlResultInformationTemplate(logger, "hola a las {Hora}", DateTime.Now);
// el log recibe:  {OriginalFormat} = "hola a las {Hora}"   y   Hora = <DateTime>
```

Las firmas nuevas, por familia:

| Familia | Firmas | Forma |
| --- | --- | --- |
| Núcleo neutral | 5 | `LogMlResultTemplate[Async](… LogLevel logLevel, string messageTemplate, params object?[] args)` sobre `ILogger`, `MlResult<T>` y `Task<MlResult<T>>` |
| Por nivel (×6) | 30 | `LogMlResult<Nivel>Template[Async](… string messageTemplate, params object?[] args)`, con `<Nivel>` = `Trace`, `Debug`, `Information`, `Warning`, `Error`, `Critical` |

**Por qué no rompe nada.** La familia nueva lleva el **sufijo `Template`**, así que es un conjunto de
nombres **disjunto** del existente: ninguna llamada escrita contra la 2.2.0 puede resolverse a una
sobrecarga nueva, ni siquiera las que pasan dos `string` sin nombre de parámetro (ver el punto 30).
Tampoco se ha modificado **ninguna** firma anterior, ni añadiéndole un parámetro opcional.

**Comportamiento.** Es coherente con el resto de la familia `LogMlResult*`:

- consulta `IsEnabled(logLevel)` **antes** de cualquier trabajo (punto 50);
- un `logger` nulo **no lanza**: no registra y devuelve el resultado de origen intacto;
- una `messageTemplate` nula **no registra nada** y devuelve el resultado de origen intacto;
- devuelve siempre el `MlResult<T>` de entrada sin tocarlo, igual que el resto de la familia.

**Qué hacer:** nada obligatorio. Si quieres aprovecharlo, busca las interpolaciones que diluyen datos
dentro del mensaje y pásalas a plantilla:

```
LogMlResult\w*\(\s*\w+\s*,\s*\$"
LogMlResult\w*\(\s*\$"
```

Y, para el **punto 54**, localiza los registros de la rama de fallo que todavía arman el texto a mano,
porque son los candidatos directos a pasar a plantilla con campos indexables:

```
LogMlResultIfFail\w*\(
LogMlResult(Trace|Debug|Information|Warning|Error|Critical)IfFail\w*\(
"ErrorMessage"|"ErrorCount"|"ExceptionType"
```

Y, para el **punto 55**, localiza las llamadas que usan el eje de `EventId` y las que usan plantilla,
porque son exactamente las que ahora pueden **unirse en una sola**:

```
LogMlResult\w*Template\w*\(
new EventId\(
```

Cruza las dos listas: donde una traza con `EventId` conviva con otra que arma el texto a mano para el
mismo hecho, puedes dejar **una sola** llamada añadiendo el sufijo `Template` y pasando el `EventId`
entre el `logger`/`logLevel` y la plantilla. La acción es **opcional**: nada de lo que ya está escrito
deja de compilar ni cambia de comportamiento.

Y, para el **punto 56**, busca si el consumidor ha intentado suplir por su cuenta los ámbitos que la
librería no tiene:

```
BeginScope
CorrelationId|correlationId
```

Si aparece un `using _logger.BeginScope(...)` envolviendo una tubería de `MlResult`, **déjalo tal
cual**: es la forma correcta hoy, y es exactamente lo que la épica 9 de la 2.4.0 se propone convertir
en API. Lo único que hay que hacer es **no** prometerle al consumidor un `WithLogScope` que todavía no
existe. Si en su lugar ve que el consumidor arrastra un `CorrelationId` a mano dentro del texto del
mensaje, puedes sugerirle que lo publique como **campo** con la plantilla del punto 53
(`"... {CorrelationId} ..."`), que es la mejora disponible sin esperar a la 2.4.0.

Cada coincidencia de las dos primeras búsquedas **sigue compilando y funcionando igual**; la acción es
opcional. Si decides migrarla, usa `MlResultLogErrorFields.DefaultTemplate` y
`MlResultLogErrorFields.From` para no inventar nombres de campo propios. La tercera búsqueda localiza
nombres de campo escritos como **literal**: sustitúyelos por las constantes
`MlResultLogErrorFields.ErrorMessageField`, `…ErrorCountField` y `…ExceptionTypeField`, porque son
contrato y un renombrado futuro no lo detectaría el compilador.

> ⚠️ **Dos matices de los marcadores.** Primero, se rellenan **por posición**, no por nombre: el
> primer argumento va al primer marcador aunque el nombre no cuadre. Segundo, el nombre del marcador
> **es la clave del campo** en el destino, así que conviene escribirlo en `PascalCase` (`{Hora}`,
> `{PedidoId}`) y mantenerlo estable: cambiarlo rompe las consultas guardadas del destino, y eso el
> compilador no lo detecta.
>
> ⚠️ La plantilla debe ser una **constante**, nunca una cadena interpolada: si escribes
> `$"hola a las {hora}"` vuelves a perder el campo y, además, el analizador `CA2254` lo señala.

---

#### 54 — Plantillas en la rama de fallo y contrato de campos de error (2.3.0) ✅ SIN RUPTURAS

El punto 53 solo cubría la rama **incondicional**. La 2.3.0 completa el trabajo y lleva la plantilla a
las cuatro familias que solo registran **cuando el resultado es fallido**, que son justamente las que
interesan para alertar:

| Familia | Registra cuando… |
| --- | --- |
| `LogMlResult*IfFailTemplate` | el resultado es fallido |
| `LogMlResult*IfFailWithValueTemplate` | es fallido **y** el detalle de error lleva un valor en los metadatos |
| `LogMlResult*IfFailWithExceptionTemplate` | es fallido **y** el detalle de error lleva una excepción |
| `LogMlResult*IfFailWithoutExceptionTemplate` | es fallido **y** el detalle de error **no** lleva excepción |

Son **172 firmas públicas nuevas**: 24 en el núcleo neutral (4 familias × 6 sobrecargas) y 24 por cada
uno de los seis ficheros de nivel. El recuento total de la clase pasa de **433** a **605**.

**De dónde salen los argumentos.** Hay **dos maneras, y conviven** (decisión `D-32` de la épica 08):

```csharp
// (1) los aporta el llamante, igual que en el punto 53
resultado.LogMlResultErrorIfFailTemplate(logger, "El pedido {PedidoId} ha fallado", pedidoId);

// (2) se derivan del MlErrorDetails con un constructor perezoso
resultado.LogMlResultErrorIfFailTemplate(logger,
                                         MlResultLogErrorFields.DefaultTemplate,
                                         MlResultLogErrorFields.From);
```

La segunda forma recibe un `Func<MlErrorDetails, object?[]>` que **no se invoca** si el nivel está
apagado, igual que los constructores de mensaje del punto 50.

**Los nombres de campo son contrato.** El tipo público nuevo `MlResultLogErrorFields` los fija:

| Constante | Valor | Qué publica |
| --- | --- | --- |
| `ErrorMessageField` | `ErrorMessage` | el resumen de errores del `MlErrorDetails` |
| `ErrorCountField` | `ErrorCount` | el número de errores |
| `ExceptionTypeField` | `ExceptionType` | el **nombre del tipo** de la excepción, o `NoExceptionValue` |
| `NoExceptionValue` | `(ninguna)` | valor explícito de ausencia, nunca `null` |
| `DefaultTemplate` | — | plantilla canónica que consume los tres campos **en el orden de `From`** |

> ⚠️ **Riesgo de ruptura silenciosa futura.** A partir de la 2.3.0 estos tres nombres son parte del
> contrato público: si una versión posterior los renombrase, las consultas guardadas del destino
> dejarían de encontrar nada y **el compilador no avisaría**. Por eso están expuestos como constantes:
> referencia `MlResultLogErrorFields.ErrorMessageField` en lugar de escribir `"ErrorMessage"` a mano.

**Por qué no rompe nada.** El sufijo `Template` mantiene el conjunto de nombres **disjunto** del
existente, así que ninguna llamada de la 2.2.0 puede resolverse a una sobrecarga nueva (ver el punto
30). No se ha modificado ninguna firma anterior.

> ⚠️ **Un matiz de resolución de sobrecargas.** Como cada familia tiene una sobrecarga con
> `params object?[]` y otra con `Func<MlErrorDetails, object?[]>`, pasar el literal `null` desnudo es
> **ambiguo** (`CS0121`), porque es convertible a las dos. Si necesitas pasar nulo, conviértelo:
> `(object?[])null!`. Es un error de compilación, no una ruptura silenciosa.

**Comportamiento.** Idéntico al del punto 53: `IsEnabled` antes de cualquier trabajo, `logger` nulo y
`messageTemplate` nula no registran ni lanzan, y el `MlResult<T>` de entrada se devuelve intacto. Un
resultado **válido** no registra nada en ninguna de las cuatro familias.

**Qué hacer:** nada obligatorio. Si ya registras fallos con mensaje fijo y quieres poder alertar por
campo, pásalos a plantilla.

---

#### 56 — Los ámbitos de registro siguen a cero, y es deliberado (2.3.0) ✅ SIN RUPTURAS

Este punto **no cambia ni una línea de código**. Está aquí porque la ausencia de una capacidad, cuando
no se explica, se interpreta como un descuido, y el consumidor acaba esperando que aparezca sola en la
siguiente versión o, peor, construyendo su diseño sobre la suposición de que llegará.

`ILogger.BeginScope` es el mecanismo del estándar para que **varias** trazas compartan contexto: todo
lo que se registre dentro del ámbito lleva adosadas sus propiedades, y el destino de trazas puede
agruparlas. En `MoralesLarios.OOFP.Logging` el recuento de `BeginScope` es **`0`**, y lo sigue siendo
después de las 242 firmas nuevas de los puntos 53, 54 y 55.

Lo que cambia es que ahora está **documentado con su motivo**. Una tubería como ésta emite tres trazas
que pertenecen a la misma operación lógica y que **nada** relaciona entre sí:

```csharp
origen.Bind(Validar)
      .LogMlResultInformationTemplate(_logger, "validado {PedidoId}", id)
      .Bind(Guardar)
      .LogMlResultInformationTemplate(_logger, "guardado {PedidoId}", id)
      .LogMlResultErrorIfFailTemplate(_logger, MlResultLogErrorFields.DefaultTemplate,
                                      MlResultLogErrorFields.From);
```

**Qué tienes que hacer como consumidor.** Nada obligatorio. Si necesitas correlacionar trazas hoy,
tienes dos vías, las dos disponibles ya:

1. **Abrir el ámbito tú mismo**, alrededor de la tubería. Es la forma correcta y no choca con nada de
   la librería:

   ```csharp
   using (_logger.BeginScope("{Operacion} de {PedidoId}", "AltaPedido", id))
   {
       var resultado = origen.Bind(Validar).Bind(Guardar)
                             .LogMlResultInformationTemplate(_logger, "procesado {PedidoId}", id);
   }
   ```

2. **Publicar la clave de correlación como campo** con la plantilla del punto 53, de modo que el
   destino pueda agrupar por consulta aunque no haya ámbito:
   `"... {CorrelationId} ..."` con el valor en los argumentos.

**Por qué no entró con los puntos 53 a 55.** Porque un ámbito es un `IDisposable` y una tubería de
métodos de extensión no tiene dónde ponerlo: cada eslabón recibe y devuelve un `MlResult<T>`, y no hay
ningún sitio natural donde cerrar el `using`. Eso abre tres preguntas que no se podían resolver de
paso, y que son las que la épica 9 tiene que contestar antes de publicar una sola firma:

- **qué pasa si el tramo envuelto lanza una excepción** —si el ámbito se cierra, si la excepción se
  convierte en `MlResult` fallido, o si se deja propagar;
- **cómo se compone con `Bind`** —si el ámbito cubre un tramo que el consumidor delimita o toda la
  tubería, y qué se registra al cerrarlo;
- **si el ámbito debe sobrevivir al `await`** —porque la variante asíncrona es precisamente donde un
  ámbito mal diseñado se rompe en silencio.

**Cómo detectarlo.** No hace falta: el compilador no interviene y el comportamiento no cambia. El
único síntoma es documental, y es el que este punto corrige.

**Dónde seguirlo.** En la épica 9 de la versión **2.4.0** y en su plan: seis historias (US-41 … US-46),
seis decisiones abiertas (`D-33` … `D-38`) y cuatro mediciones que hay que hacer **antes** de decidir.
Si esas mediciones demuestran que escribir el `using` a mano no estorba lo suficiente, la decisión
`D-33` se cerrará descartando la API y los ámbitos seguirán siendo responsabilidad del consumidor.

---

#### 55 — El eje `EventId` se cruza con las plantillas de registro estructurado (2.3.0) ✅ SIN RUPTURAS

Hasta la 2.3.0 el consumidor tenía que **elegir**. O usaba el eje de `EventId` del punto 51, y entonces
emitía un `string` plano; o usaba la plantilla del punto 53, y entonces renunciaba al `EventId` con el
que filtra y agrupa en su destino de trazas. La nota del punto 51 decía expresamente que los ejes «no
se combinan», y era verdad.

Este punto **añade el cruce** que faltaba, en un fichero propio,
`MlResultLogExtensions.TemplateEventId.cs`, con **35 firmas nuevas**:

| Familia | Firmas | Formas |
|---------|-------:|--------|
| `LogMlResultTemplate` (genérica, con `LogLevel` expreso) | 5 | sobre `ILogger`, sobre `MlResult<T>` y sobre `Task<MlResult<T>>`, en sus variantes síncrona y `Async` |
| `LogMlResultTraceTemplate` … `LogMlResultCriticalTemplate` | 30 | las mismas 5 formas por cada uno de los seis niveles |

Antes de la 2.3.0 había que partir la llamada en dos, y la traza con campos perdía el evento:

```csharp
// antes · o el EventId, o los campos
source.LogMlResultInformation(_logger, new EventId(1001, "PedidoCreado"), $"el pedido {id} se ha creado");
```

Ahora las dos cosas viajan juntas, y los marcadores siguen llegando como **campos indexables**:

```csharp
// ahora · el EventId y los campos, en la misma llamada
source.LogMlResultInformationTemplate(_logger, new EventId(1001, "PedidoCreado"),
                                      "el pedido {PedidoId} se ha creado", pedido.Id);
```

**Alcance exacto, y por qué es exacto.** El cruce llega hasta donde llegaba el eje de `EventId`, y no
más allá:

- ✅ familia genérica `LogMlResultTemplate` y las **seis** de nivel;
- ❌ **no** las familias condicionales de plantilla (`LogMlResultIfFailTemplate` y las otras tres del
  punto 54): el eje de `EventId` nunca llegó a las familias condicionales y seguir el patrón habría
  multiplicado la superficie pública sin demanda que lo justifique;
- ❌ **no** el cruce con `ILogger<TCategory>`: ese eje se mantiene aislado, igual que en la 2.2.0.

**Comportamiento.** Idéntico al del punto 53, parámetro a parámetro: `IsEnabled` se consulta **antes**
de cualquier trabajo, un `logger` nulo o una `messageTemplate` nula **no registran ni lanzan**, y el
`MlResult<T>` de entrada se devuelve **intacto**, válido o fallido. La única diferencia es que la
llamada subyacente pasa a ser `logger.Log(logLevel, eventId, messageTemplate, args)`.

**Por qué no rompe nada.** Las 35 firmas son **nuevas**, no se ha modificado ninguna anterior, y el
`EventId` va en **posición propia** entre el `logger`/`logLevel` y la plantilla, así que una llamada de
la 2.3.0 sin `EventId` **no puede** resolverse a la sobrecarga nueva. Se verificó compilando una llamada
de cada forma **sin nombres de parámetro** y con un `ILogger<TCategory>` **sin *casting***: el build en
Release da **0 errores**, sin un solo `CS0121`.

**Qué hacer:** nada. Si ya usabas `EventId` y habías renunciado a la plantilla —o al contrario—, ahora
puedes unir las dos en una sola llamada añadiendo el sufijo `Template`.

---

#### 57 — Los parámetros de plantilla se anotan con `[StringSyntax]` (2.3.0) ✅ SIN RUPTURAS

Las **241** apariciones del parámetro `messageTemplate` de las familias de plantilla (puntos 53, 54 y
55) quedan anotadas con `[StringSyntax("MessageTemplate")]`. Es una anotación **puramente
declarativa**: no cambia ni una firma, ni un tipo de retorno, ni un comportamiento.

| Fichero | Parámetros anotados |
| --- | ---: |
| `MlResultLogExtensions.Template.cs` | 6 |
| `MlResultLogExtensions.TemplateEventId.cs` | 36 |
| `MlResultLogExtensions.TemplateFail.cs` | 25 |
| Los seis ficheros de nivel (`Trace` … `Critical`) | 29 cada uno · **174** |
| **Total** | **241** |

**Qué gana el consumidor.** Su editor y sus analizadores pasan a reconocer la cadena como lo que es,
una plantilla de registro: coloreado de los marcadores, aviso si el recuento de marcadores no cuadra
con el de argumentos y aviso si la plantilla llega **interpolada** en lugar de constante. Es la pieza
que faltaba para que el matiz documentado en los puntos 53 y 54 —«la plantilla debe ser una
constante»— lo vigile la herramienta y no la memoria de quien escribe la llamada.

**La medición de `CA2254`.** Se compiló un proyecto **sonda** fuera de la solución, con
`EnableNETAnalyzers`, `AnalysisLevel=latest-all`, `AnalysisMode=All` y `TreatWarningsAsErrors=true`,
que ejercita las cinco formas de la familia: sobre un `ILogger`, sobre un resultado válido, en la rama
de fallo, con `EventId` y en variante `Async`. Resultado: **`CA2254 = 0`**, build con `EXIT = 0` y
**cero diagnósticos**.

Ese `0` **no es un falso negativo**: la sonda incluye, a propósito, una llamada **de control** directa
a `ILogger.Log`, y esa sí emite `CA1848` y `CA1873`, lo que demuestra que los analizadores estaban
activos. `CA2254` solo se dispara sobre las llamadas directas al registrador, y esas viven **dentro**
de la librería, tras un `#pragma warning disable CA2254` acotado al núcleo privado que recibe la
plantilla del consumidor en tiempo de ejecución.

> ⚠️ **Matiz que sí te puede aparecer.** Con analizadores estrictos, llamar a esta familia puede
> seguir emitiendo **`CA1848`** («usar los delegados de `LoggerMessage`»). Es **esperado** y se puede
> silenciar sin riesgo: satisfacerlo exigiría plantillas conocidas en tiempo de compilación, que es
> justo lo que esta API no puede imponer, porque la plantilla la aporta el consumidor en la llamada.
> No existe —ni está previsto— ningún `LoggerMessage.Define` en la librería.

**Qué hacer:** nada. Si ya tenías `CA2254` activado y silenciado a mano alrededor de estas llamadas,
puedes **retirar la supresión**: ya no hace falta.

---

#### 58 — La sobrecarga `async` de `LogCompletedResult` recupera su sufijo `Async` (2.3.0)

La épica 4 de la **2.2.0** renombró la familia `LogMlResultFinal*` a `LogCompletedResult*` (punto 47) y
normalizó el convenio «todo miembro que devuelve una `Task` termina en `Async`». De las cinco
sobrecargas de esa familia, **cuatro** quedaron bien: tres sincrónicas sin sufijo y una `Async`. La
quinta se quedó a medias: recibía una `Task<MlResult<T>>`, era `async`, devolvía `Task<MlResult<T>>`…
y se llamaba `LogCompletedResult`, **sin sufijo**. Nadie lo detectó porque ningún test miraba el
convenio, solo los nombres uno a uno.

```csharp
// 2.2.0 — async, devuelve Task, y NO termina en Async
public static async Task<MlResult<T>> LogCompletedResult<T>(this Task<MlResult<T>> sourceAsync,
                                                            ILogger              logger,
                                                            string               validMessage,
                                                            string               failMessage)

// 2.3.0 — el nombre dice la verdad
public static async Task<MlResult<T>> LogCompletedResultAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                 ILogger              logger,
                                                                 string               validMessage,
                                                                 string               failMessage)
```

**Es la única ruptura de la 2.3.0.** Las otras cinco (puntos 53 a 57) son aditivas o documentales.

**Qué hacer:** renombrar la llamada. El puente `[Obsolete]` mantiene el código compilando con un
**`CS0618`**, igual que los puentes de la épica 4, así que la migración puede ser gradual; pero el
puente **desaparece en la 3.0.0** y entonces el error será `CS1061`.

```csharp
// antes
await miTareaDeResultado.LogCompletedResult(logger, "todo bien", "ha fallado");

// después
await miTareaDeResultado.LogCompletedResultAsync(logger, "todo bien", "ha fallado");
```

> 🧭 **Cómo saber si te afecta.** Solo afecta a la sobrecarga que recibe una **`Task<MlResult<T>>`** y
> dos `string`. La sobrecarga sincrónica `LogCompletedResult(this MlResult<T>, ILogger, string, string)`
> **no cambia de nombre** y seguirá siendo válida: si tu receptor no es una tarea, no tienes nada que
> hacer. El compilador lo distingue por ti, porque el aviso `CS0618` señala exactamente la llamada
> afectada.

**Qué más se ha saneado en esta historia**, sin efecto para el consumidor: la región
`LogMlResultCritical` del fichero `MlResultLogExtensions.Trace.cs` estaba **mal etiquetada** —era un
copia-pega de 2017— y pasa a llamarse `LogMlResultTrace`. Es una `#region`, no una firma: no cambia ni
la API ni el comportamiento. Y, para que ninguno de los dos defectos pueda volver, la matriz de tests
incorpora tres comprobaciones nuevas: una que exige que las **once regiones** de cada fichero de nivel
empiecen por `LogMlResult<Nivel>`, otra que exige que **toda firma pública vigente que reciba una
`Task` termine en `Async`** —los puentes `[Obsolete]` quedan excluidos, que para eso existen— y una
tercera que vigila que el puente siga marcado como obsoleto **con aviso y no con error**.

---

#### 59 — El `README.md` de Logging ya no dice que no haya registro estructurado (2.3.0) ✅ SIN RUPTURAS

No hay cambio de código en este punto: **no hay nada que migrar**. Se registra porque el `README.md` de
`MoralesLarios.OOFP.Logging` es la fuente que lee el consumidor antes de escribir la primera línea, y
hasta la 2.2.0 **le decía lo contrario de lo que ahora es verdad**. Si no se avisa, el consumidor que ya
leyó ese documento seguirá creyendo que la librería no puede publicar campos y seguirá aplicando el
apaño que el propio `README.md` le recomendaba.

Las **seis** afirmaciones que la familia de plantillas (puntos 53, 54, 55 y 57) ha falsificado, y que
quedan corregidas en la 2.3.0:

| Dónde | Decía | Dice ahora |
| --- | --- | --- |
| Particularidad 7 | «Se usa `logger.Log(logLevel, message)`, **no logging estructurado**» | el título se acota a «las familias de **mensaje compuesto**», y remite a la familia 8 |
| `⚠️ Lo que NO incluye` | «**No hay logging estructurado** […] No hay sobrecargas con plantilla y `params object[] args`» | el límite se acota a las familias de mensaje compuesto, y el contraejemplo pasa a ser el de la **captura silenciosa** |
| Ejemplo 7 | «❌ esperar logging estructurado […] ✅ interpolar (aceptando que se pierde el campo)» | ✅ es `…Template`; ❌ es interpolar la plantilla y ❌ es pasar dos `string` |
| Mejor práctica 9 | «Si necesitas logging estructurado de verdad, llama a `ILogger` **directamente** en un `ExecSelf`/`Match`» (ahora `Tap`; véase el punto 95) | usa `…Template`: **ya no hace falta** salir del raíl |
| Resumen | «⚠️ Límites importantes: **no hay logging estructurado**…» | el límite se acota, y se añade un punto propio para la familia 8 y `MlResultLogErrorFields` |
| Tabla de decisión rápida | no contemplaba el caso | dos filas nuevas: «emitir campos indexables» y «registrar un fallo con campos canónicos» |

**Qué hacer:** si en tu proyecto bajaste a `ILogger` dentro de un `Tap`/`Match` **solo** para poder
publicar campos —que es exactamente lo que la mejor práctica 9 recomendaba—, ese apaño ya no es
necesario: la llamada equivalente con `…Template` mantiene el raíl y devuelve el `MlResult<T>` intacto.

```csharp
// antes — había que salir del raíl para publicar campos
source.Tap(_ => _logger.LogInformation("Pedido {Id} creado", pedidoId));

// después — la familia 8 lo hace sin salir del raíl
source.LogMlResultInformationTemplate(_logger, "Pedido {Id} creado", pedidoId);
```

> 🧭 **Cómo saber si te afecta.** No afecta a la compilación ni al comportamiento: el apaño antiguo
> **sigue funcionando**. Te afecta solo como oportunidad. La señal es tener un `Tap` o un `Match`
> cuyo único contenido sea una llamada a `_logger.Log*`.

**Nota de contrato.** La sección nueva deja escrito que los tres nombres de campo de
`MlResultLogErrorFields` —`ErrorMessage`, `ErrorCount` y `ExceptionType`— son **contrato**: cambiarlos
sería una **ruptura silenciosa** para cualquier consulta, panel o alerta del destino de registro. Es la
misma advertencia del punto 54, repetida aquí porque es el sitio donde el consumidor la va a leer.

---

#### 60 — Los ámbitos de registro ya existen: la familia `WithLogScope` (2.4.0) ✅ SIN RUPTURAS

El punto 56 dejó escrito que el recuento de `BeginScope` en `MoralesLarios.OOFP.Logging` era **`0`** y
que eso era deliberado, porque los ámbitos planteaban tres preguntas de diseño propias. La 2.4.0 las
responde: la familia **`WithLogScope`** aporta **16 firmas nuevas** y el recuento de `BeginScope` en
producción pasa a **`8`**. **No hay ninguna ruptura**: ningún nombre anterior cambia y ninguna firma
previa se modifica.

**El problema que resuelve.** Un `EventId` dice **qué clase de suceso** es una traza; no dice **en qué
ejecución** se ha producido. Dos altas de pedido simultáneas emiten los mismos `EventId` y el destino de
registro no puede separarlas. Eso es precisamente lo que hace un ámbito: cuelga unas propiedades
comunes de **todas** las trazas que se emitan dentro de un tramo.

```csharp
// antes — el ámbito había que abrirlo a mano, y la tubería quedaba partida en dos
using (_logger.BeginScope("pedido {PedidoId}", nuevo.Id))
{
    var resultado = await MlResult.Empty()
                                  .BindAsync(_ => Validar(nuevo))
                                  .BindAsync(_repo.AddAsync);
}

// después — el ámbito envuelve el tramo sin salir del raíl
var resultado = await MlResult.Empty()
                              .WithLogScopeAsync(_logger,
                                                 "pedido {PedidoId} del cliente {ClienteId}",
                                                 [nuevo.Id, nuevo.ClienteId],
                                                 sectionAsync: _ => Validar(nuevo)
                                                                        .BindAsync(_repo.AddAsync));
```

**El catálogo: 16 firmas en cuatro ficheros.**

| Fichero | Firmas | Qué aporta |
| --- | --- | --- |
| `MlResultLogScopeExtensions.cs` | **2** | `WithLogScope` sincrónico: una sobrecarga con **plantilla + argumentos** y otra con **diccionario de propiedades** |
| `MlResultLogScopeExtensions.Async.cs` | **6** | `WithLogScopeAsync`: las tres combinaciones habituales de receptor y tramo (`MlResult<T>`/`Task<MlResult<T>>` × tramo sincrónico/asíncrono), por cada una de las dos formas de dar las propiedades |
| `MlResultLogScopeExtensions.Try.cs` | **2** | `TryWithLogScope`: igual que la anterior, pero **captura** la excepción del tramo |
| `MlResultLogScopeExtensions.TryAsync.cs` | **6** | `TryWithLogScopeAsync` |

Las propiedades se pueden dar de **dos** formas, y la elección no es estética:

- **Plantilla + argumentos** — `"pedido {PedidoId} del cliente {ClienteId}", [17, 4]` — es la forma
  recomendada. El parámetro va anotado con `[StringSyntax("MessageTemplate")]` (punto 57), así que el
  editor colorea los marcadores y los analizadores vigilan el recuento.
- **Diccionario** — `IEnumerable<KeyValuePair<string, object?>>` — se entrega **tal cual** a
  `BeginScope`. Es la vía para colgar un identificador de correlación propio.

**Tres garantías de comportamiento que conviene conocer:**

1. **El ámbito es transparente**: no emite ninguna traza propia, ni al abrirse ni al cerrarse. Si
   quieres una traza de apertura, emítela tú **dentro** del tramo.
2. **Se cierra siempre**, en un `finally`, también cuando el tramo lanza.
3. **La excepción**: `WithLogScope` la **propaga** —el ámbito se cierra, pero la excepción sigue su
   camino—; `TryWithLogScope` la convierte en un `MlResult<T>` **fallido** con la excepción en los
   metadatos, recuperable con `GetException()`.

**Qué tienes que hacer como consumidor.** Nada obligatorio: todo lo anterior sigue compilando y
comportándose igual. Si ya abrías ámbitos a mano con `using (_logger.BeginScope(...))`, puedes dejarlo
tal cual —no choca con nada— o pasarlo a `WithLogScope` para que la tubería no quede partida.

> ⚠️ **El límite que queda.** El ámbito asíncrono **no** cubre una tarea que ya estuviera en marcha
> antes de abrirlo: si la `Task` se creó fuera, sus trazas pueden emitirse fuera del ámbito. Arranca la
> tarea **desde** el tramo. Y el cruce del ámbito con `EventId`, con los seis niveles o con
> `ILogger<TCategory>` **no existe**, y es una decisión medida: habría multiplicado las 8 firmas
> genéricas por 8 sin aportar nada que el tramo no pueda hacer ya. El identificador de correlación
> generado por la librería queda aplazado a la **3.0.0**.

---

#### 61 — La planificación se centraliza en una sola versión `2.0.0` (2.0.0) ✅ SIN RUPTURAS

Este punto **no toca código**. Está aquí porque los puntos **38 a 60** de esta misma sección citan las
versiones `2.1.1`, `2.2.0`, `2.3.0` y `2.4.0`, y conviene dejar escrito, de una vez y en el sitio donde
se va a leer, qué eran realmente esas versiones: **etiquetas de planificación internas**, no paquetes.

**Ninguna de ellas se publicó nunca en NuGet.** Se usaron para ordenar el trabajo mientras se hacía, y
el resultado de todas ellas —el renombrado del núcleo, el saneamiento de `MoralesLarios.OOFP.Logging`,
el registro estructurado con plantillas y los ámbitos de registro— forma parte de la **2.0.0**. Los
**17** proyectos del repositorio que declaran versión dicen `2.0.0`, y no hay ningún
`Directory.Build.props` ni `VersionPrefix` que lo contradiga.

En consecuencia, la carpeta de planificación se ha reorganizado:

```text
ANTES                                   AHORA
docs_next/Next_Versions/                docs_next/Next_Versions/
  2.1/            (sin empezar)           2.0.0/
  2.1.1/Core/     (hecho)                   README.md          ← índice de la planificación
  2.2.0/Logging/  (hecho)                   Pendientes/        ← 10 documentos por hacer
  2.3.0/Logging/  (hecho)                   Realizados/Core/   ← 5 documentos ya aplicados
  2.4.0/Logging/  (hecho)                   Realizados/Logging/← 12 documentos ya aplicados
```

Y tres documentos de `Realizados/Logging/` han tenido que **desambiguarse**, porque los tres se
llamaban `README.md` en su carpeta de origen:

| Antes | Ahora |
| --- | --- |
| `2.2.0/Logging/README.md` | `Realizados/Logging/README.md` (épicas 1-7) |
| `2.3.0/Logging/README.md` | `Realizados/Logging/README-Epica-08.md` |
| `2.4.0/Logging/README.md` | `Realizados/Logging/README-Epica-09.md` |

**Qué tienes que hacer como consumidor.** Nada, salvo que **enlaces** a los documentos de planificación
de este repositorio desde tu propia documentación, tus notas de migración o tus incidencias. En ese
caso, reescribe las rutas con la tabla de equivalencias de la **sección 15 del anexo de renombrados**
(`oofp-upgrade-2.renames.md`).

> 🧭 **Cómo leer los puntos 38 a 60 a partir de ahora.** La versión que aparece entre paréntesis en
> cada título es el **tramo de planificación** en el que se hizo el trabajo, no la versión en la que lo
> vas a recibir: lo recibes todo en la **2.0.0**. Las notas de salto del apéndice («si vienes de una
> 2.0.x y solo quieres subir a la 2.1.1…») se conservan por trazabilidad histórica, pero en la práctica
> **solo existe un salto**: `1.x → 2.0.0`, y se aplica este prompt de principio a fin.

> ⚠️ **El texto histórico no se ha reescrito a propósito.** Dentro de los documentos de planificación y
> de algunos comentarios XML del código siguen apareciendo frases como «*la épica 6 de la 2.2.0*» o
> «*hasta la 2.3.0 el espía devolvía un `NullScope`*». Son **narrativa histórica** y describen
> correctamente el orden en que ocurrieron las cosas; cambiarlas habría falseado el relato sin aportar
> nada. Lo que sí se ha normalizado son las **cabeceras** de los documentos, que son las que declaran la
> versión de destino.

---

#### 62 — `Scoped` pasa a ser el único ciclo de vida del registro de dependencias (2.0.0) ⚠️ **RUPTURA DE COMPILACIÓN**

Hasta ahora la librería ofrecía el **ciclo de vida como eje de la API**: por cada cosa registrable había
una variante `Transient`, otra `Scoped` y otra `Singleton`. Eso sumaba **12 métodos públicos** y **9
puentes `[Obsolete]`** que no aportaban nada, porque la elección correcta era **siempre la misma**: un
repositorio vive *al lado* del `DbContext` que recibe por constructor, y ese contexto es `Scoped`.
Alinear los dos es lo natural. Las otras dos variantes eran, cada una a su manera, un error:

- `Singleton` era **una trampa**, porque un repositorio `Singleton` que depende de un `DbContext`
  `Scoped` es una *captive dependency*: el contenedor la rechaza, o —con `ValidateScopes` desactivado—
  la deja pasar y revienta en producción.
- `Transient` era **duplicación inútil**: creaba un envoltorio sin estado por cada inyección, cuando
  todos acababan compartiendo el mismo contexto de todas formas.

La 2.0.0 **retira el eje entero** y deja un solo ciclo de vida: `Scoped`. Así, todos los repositorios de
un mismo ámbito comparten contexto y unidad de trabajo, dos resoluciones del mismo repositorio dentro de
la misma petición devuelven la **misma** instancia, y la vida del repositorio termina exactamente cuando
termina la del contexto.

**Antes (1.x / 2.0.0 preliminar):**

```csharp
// Repositorios: tres métodos, uno por ciclo de vida
builder.Services.AddOofpRepositories<Vino, VinosContext>();            // registraba Scoped
builder.Services.AddOofpRepositoriesTransient<Vino, VinosContext>();
builder.Services.AddOofpRepositoriesSingleton<Vino, VinosContext>();   // ⚠️ captive dependency

// Y los tres puentes [Obsolete] heredados de la 1.x
builder.Services.AddScopedOOFPRepos<Vino, VinosContext>();
builder.Services.AddTransientOOFPRepos<Vino, VinosContext>();
builder.Services.AddSingletonOOFPRepos<Vino, VinosContext>();

// Servicios CRUD: seis métodos, tres ciclos de vida x dos modos
builder.Services.AddScopedCrudServicesFpWithoutRepositories();
builder.Services.AddTransientCrudServicesFpWithoutRepositories();
builder.Services.AddSingletonCrudServicesFpWithoutRepositories();
builder.Services.AddScopedCrudServicesDuplexFpWithoutRepositories();
builder.Services.AddTransientCrudServicesDuplexFpWithoutRepositories();
builder.Services.AddSingletonCrudServicesDuplexFpWithoutRepositories();
```

**Ahora (2.0.0):**

```csharp
// Repositorios: UN método. Registra las ocho interfaces funcionales como Scoped.
builder.Services.AddOofpRepositories<Vino, VinosContext>();

// Servicios CRUD: DOS métodos, uno por modo. Los dos registran como Scoped.
builder.Services.AddCrudServicesFpWithoutRepositories();
builder.Services.AddCrudServicesDuplexFpWithoutRepositories();
```

**Métodos públicos retirados (12):**

| Retirado | Sustituto |
| --- | --- |
| `AddOofpRepositoriesTransient<T, TContext>()` | `AddOofpRepositories<T, TContext>()` |
| `AddOofpRepositoriesSingleton<T, TContext>()` | `AddOofpRepositories<T, TContext>()` |
| `AddTransientOOFPRepos<T, TContext>()` *(puente `[Obsolete]`)* | `AddOofpRepositories<T, TContext>()` |
| `AddScopedOOFPRepos<T, TContext>()` *(puente `[Obsolete]`)* | `AddOofpRepositories<T, TContext>()` |
| `AddSingletonOOFPRepos<T, TContext>()` *(puente `[Obsolete]`)* | `AddOofpRepositories<T, TContext>()` |
| `AddTransientCrudServicesFpWithoutRepositories()` | `AddCrudServicesFpWithoutRepositories()` |
| `AddScopedCrudServicesFpWithoutRepositories()` | `AddCrudServicesFpWithoutRepositories()` |
| `AddSingletonCrudServicesFpWithoutRepositories()` | `AddCrudServicesFpWithoutRepositories()` |
| `AddTransientCrudServicesDuplexFpWithoutRepositories()` | `AddCrudServicesDuplexFpWithoutRepositories()` |
| `AddScopedCrudServicesDuplexFpWithoutRepositories()` | `AddCrudServicesDuplexFpWithoutRepositories()` |
| `AddSingletonCrudServicesDuplexFpWithoutRepositories()` | `AddCrudServicesDuplexFpWithoutRepositories()` |
| los 6 puentes `[Obsolete]` de `Add*GenServicesFpWithoutReposGeneral` *(fichero completo eliminado)* | `AddCrudServices[Duplex]FpWithoutRepositories()` |

> ⚠️ `ResolveRepoFp<TRepo>()` también se retiró junto con `GetRepository<TRepo>()`; no queda un
> puente estático para resolver repositorios. La migración a inyección de dependencias se detalla en
> el **punto 69**.

**Qué tienes que hacer como consumidor.**

1. Si llamabas a `AddOofpRepositoriesTransient` o a `AddOofpRepositoriesSingleton`, cámbialas por
   `AddOofpRepositories`. El compilador te lo señala con `CS1061`.
2. Si llamabas a `Add{Transient|Scoped|Singleton}OOFPRepos`, cámbialas también por `AddOofpRepositories`.
   Antes eran avisos `CS0618`; ahora son **errores**.
3. Si llamabas a cualquiera de las seis `Add{Transient|Scoped|Singleton}CrudServices[Duplex]FpWithoutRepositories`,
   quítale el prefijo del ciclo de vida.

> ✅ **Si llamabas a `AddOofpRepositories` o a `AddOofpRepositoriesScoped`, el comportamiento es
> EXACTAMENTE el mismo que antes.** En la 1.x `AddOofpRepositories` ya registraba `Scoped`, y
> `AddOofpRepositoriesScoped` era su variante explícita. El cambio es **solo de nombre** y **solo** en el
> segundo caso: no hay ninguna ruptura silenciosa que revisar, el `DbContext` sigue siendo `Scoped` y la
> unidad de trabajo **no** cambia.

> ⚠️ **Si llamabas a una variante `Transient` o `Singleton`, el ciclo de vida sí cambia, y el compilador
> no te lo va a avisar después de renombrar la llamada.** Esta es la única parte silenciosa del punto:
>
> - Viniendo de **`Transient`**: dos inyecciones del mismo repositorio dentro de la misma petición
>   recibían **dos instancias distintas** y ahora reciben **la misma**. Si tu repositorio derivado
>   guardaba estado propio (un contador, una caché, un *flag*), ese estado ya **no** está aislado por
>   inyección: se comparte durante todo el ámbito.
> - Viniendo de **`Singleton`**: el repositorio dejará de sobrevivir entre peticiones. Si tenías una
>   clase `Singleton` que inyectaba un repositorio, ese montaje **ya no es posible**, y es intencionado:
>   era una *captive dependency* del `DbContext`. Inyecta un `IServiceScopeFactory` en la clase
>   `Singleton`, abre un ámbito y resuelve el repositorio dentro.

```csharp
// ⚠️ Solo si venías de AddOofpRepositoriesTransient: los dos campos son ahora el MISMO objeto
public class VinosController(IEfReadRepository<Vino> lector, IEfWriteRepository<Vino> escritor)
{
    // si guardabas estado en el repositorio, con Transient estaba aislado y con Scoped SE COMPARTE.
}
```

> 🧭 **Lo que no cambia en ningún caso**: el `DbContext` lo registra `AddDbContext` como `Scoped`, así
> que **todos** los repositorios de la misma petición siguen compartiendo el **mismo** contexto y la
> misma unidad de trabajo. Si tus repositorios no guardan estado propio —y los de la librería no lo
> guardan—, **no hay nada que hacer** más allá de renombrar las llamadas.

#### 63 — `EfRepository` y `ThrowingEfRepository` dejan de implementar `IDisposable` (2.0.0) ⚠️ **RUPTURA DE COMPILACIÓN**

Las dos clases base de los repositorios implementaban `IDisposable`, y su `Dispose()` hacía esto:

```csharp
// ANTES (1.x / 2.0.0 preliminar)
public void Dispose() => GetContext()?.Dispose();
```

Eso es **incorrecto por diseño**: el repositorio **no es el propietario** del `DbContext`, lo recibe del
contenedor. El dueño es `AddDbContext`, y el contenedor **rastrea las instancias `IDisposable` que crea**
y llama a su `Dispose()` al cerrar el ámbito. Resultado: el repositorio destruía un `DbContext`
compartido que todavía estaban usando los demás repositorios de la misma petición.

**Ahora (2.0.0):** ninguna de las dos clases implementa `IDisposable`. El `DbContext` lo libera **solo**
el contenedor, al cerrar el ámbito que lo creó.

```csharp
// ANTES
using (var repo = serviceProvider.GetRequiredService<IEfCrudRepository<Vino>>())
{
    var resultado = await repo.TryGetAllAsync();
}   // ⚠️ aquí se destruía el DbContext de TODA la petición

// AHORA
var repo = serviceProvider.GetRequiredService<IEfCrudRepository<Vino>>();
var resultado = await repo.TryGetAllAsync();
// el DbContext lo libera el contenedor al cerrar el ámbito
```

**Qué tienes que hacer como consumidor.**

1. Quita los `using` (declaración o sentencia) que envolvieran un repositorio de la librería. El
   compilador te lo señala con `CS1674` (*«no implementa IDisposable»*).
2. Quita las llamadas explícitas a `repo.Dispose()` → `CS1061`.
3. Si derivabas de `EfRepository` o de `ThrowingEfRepository` y escribías
   `public override void Dispose()`, quita el `override` → `CS0115`.
4. Si **tu** repositorio derivado tiene recursos propios que liberar, implementa `IDisposable` **en tu
   clase** y libera **solo lo tuyo**: **no** llames a `Dispose()` sobre el `DbContext`.

> 🧭 Esta ruptura **no es silenciosa**: todo lo que había que tocar deja de compilar. Si tu proyecto
> compila sin cambios, no te afecta.

#### 64 — El servicio de `MoralesLarios.OOFP.FileSystem` pasa de `Singleton` a `Scoped` (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Para que el criterio del punto 62 sea **uno solo en toda la librería**, `AddOOFPIO()` deja de registrar
`IMlFileSystem` como `Singleton`:

```csharp
// ANTES
services.AddSingleton<IMlFileSystem, MlFileSystem>();

// AHORA
services.AddScoped<IMlFileSystem, MlFileSystem>();
```

`MlFileSystem` **no tiene estado**: cada método abre, lee o escribe y vuelve. Por eso el cambio es
inocuo en la práctica y por eso compila igual. Pero **es una ruptura de contrato silenciosa**, porque ya
no se garantiza una única instancia compartida en todo el proceso: ahora hay **una por ámbito**.

**Cómo detectarla.** Busca código que dependiera de la identidad **global** de la instancia:

```csharp
// ❌ Esto antes era true entre ámbitos distintos y ahora es false
using var ambito1 = sp.CreateScope();
using var ambito2 = sp.CreateScope();
var a = ambito1.ServiceProvider.GetRequiredService<IMlFileSystem>();
var b = ambito2.ServiceProvider.GetRequiredService<IMlFileSystem>();
Assert.Same(a, b);
```

**Qué tienes que hacer como consumidor.** Normalmente **nada**. Dos casos a revisar:

1. **Tests** que afirmaran `Assert.Same` / `ReferenceEquals` sobre `IMlFileSystem` **entre ámbitos
   distintos**: invierte la aserción a `Assert.NotSame`, o resuelve las dos veces dentro del **mismo**
   ámbito, donde `Assert.Same` sigue siendo cierto.
2. **Decoradores propios con estado** (una caché de rutas, un contador de accesos) registrados como
   `IMlFileSystem` sobre el de la librería: ese estado ya **no** se comparte entre peticiones. Si lo
   necesitas compartido, registra **tu** decorador explícitamente como `Singleton` después de
   `AddOOFPIO()` —la última llamada gana— o mueve el estado a un servicio `Singleton` aparte.

> ✅ El único `AddSingleton` que queda en el repositorio está en
> `MoralesLarios.OOFP.Logging.Sample/Program.cs` y registra el `ILoggerFactory` de **Serilog** con
> `dispose: false`. Es infraestructura de un tercero que **debe** ser `Singleton`, no forma parte de la
> API pública de la librería y por tanto **queda fuera** de este criterio.

#### 65 — El lector de configuración pasa de `Transient` a `Scoped` (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Por el mismo criterio del punto 62, `AddMlConfigurationReader(configuration)` deja de registrar
`IMlConfigurationReader` como `Transient`:

```csharp
// ANTES
services.AddTransient<IMlConfigurationReader>(x => new MlConfigurationReader(configuration));

// AHORA
services.AddScoped<IMlConfigurationReader>(x => new MlConfigurationReader(configuration));
```

La lambda sigue **capturando** la `IConfiguration` que se le pasa, así que lo que se lee no cambia: lo
único que cambia es **cuántas instancias** del lector se crean.

**Cómo detectarla.** Dos resoluciones dentro del mismo ámbito devolvían **objetos distintos** y ahora
devuelven **el mismo**:

```csharp
// ❌ Esto antes era NotSame y ahora es Same (dentro del mismo ámbito)
var a = sp.GetRequiredService<IMlConfigurationReader>();
var b = sp.GetRequiredService<IMlConfigurationReader>();
Assert.NotSame(a, b);
```

**Qué tienes que hacer como consumidor.** Casi siempre **nada**: `MlConfigurationReader` no tiene estado
mutable, solo envuelve la `IConfiguration`. Revísalo solo si lo habías **decorado** o **heredado**
añadiendo estado propio, o si un test afirmaba la identidad de la instancia.

> 💡 Un `Singleton` habría sido algo más eficiente aquí, pero la **coherencia vale más**: crear el objeto
> es trivial, y así solo hay **un** ciclo de vida que recordar en toda la librería.

#### 66 — La capa HTTP pasa de `Transient` a `Scoped` (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Lo mismo en `MoralesLarios.OOFP.Http`. Son **seis** registraciones, en tres métodos de extensión:

```csharp
// ANTES
services.AddTransient<IHttpApiInvoker, HttpApiInvoker>();                 // AddMlHttp()
services.AddTransient<TService, TImpl>();                                 // AddRestClient<TService, TImpl>()
services.AddTransient<IRestClientFp<TDto>>(…);                            // AddRestClient<TDto, …>()
services.AddTransient<IRestClientFp<TRequest, TResponse>>(…);             // AddCompositeKeyRestClient<…>()

// AHORA
services.AddScoped<IHttpApiInvoker, HttpApiInvoker>();
services.AddScoped<TService, TImpl>();
services.AddScoped<IRestClientFp<TDto>>(…);
services.AddScoped<IRestClientFp<TRequest, TResponse>>(…);
```

**Qué tienes que hacer como consumidor.** Normalmente **nada**. `HttpApiInvoker` y los clientes REST de
la librería no guardan estado mutable, y el `HttpClient` lo sigue gestionando `IHttpClientFactory` con su
propio ciclo de vida de *handlers*, que **no** cambia.

> ⚠️ Lo que **sí** hay que revisar: si tu implementación de cliente REST —la `TImpl` que le pasas a
> `AddRestClient<TService, TImpl>()`, o una clase derivada de `RestClientFp<…>` /
> `CompositeKeyRestClientFp<…>`— **guarda estado mutable** entre llamadas (una caché de respuestas, un
> *token* refrescado, un contador de reintentos), ese estado pasa a **compartirse durante todo el
> ámbito** en lugar de nacer y morir con cada inyección. Si eso te importa, mueve el estado a un servicio
> aparte con el ciclo de vida que de verdad necesite.

> ⚠️ Y, al revés: si tenías una clase **`Singleton`** que inyectaba un `IHttpApiInvoker` o un cliente
> REST de la librería, eso **deja de validar** con `ValidateScopes` activado, porque ahora es una
> *captive dependency*. Inyecta un `IServiceScopeFactory` y resuelve el cliente dentro de un ámbito.

**Cómo detectarla.** Busca `AddMlHttp`, `AddRestClient` y `AddCompositeKeyRestClient` en tu
configuración, y cualquier test que afirmara `Assert.NotSame` sobre un cliente REST resuelto dos veces
en el mismo ámbito.

#### 67 — `IGetContextable` cambia de namespace (2.0.0) ⚠️ **RUPTURA DE COMPILACIÓN**

El contrato continúa siendo público, pero se movió junto con `EfRepository` a `MoralesLarios.OOFP.EntityFrameworkCore.Repositories`.

```csharp
// ANTES
using MoralesLarios.OOFP.EntityFrameworkCore.Repositories.Imperative;

// AHORA
using MoralesLarios.OOFP.EntityFrameworkCore.Repositories;
```

Como consumidor, cambia el `using` o el nombre cualificado; no existe un puente en el namespace anterior.
Detecta el caso buscando `MoralesLarios.OOFP.EntityFrameworkCore.Repositories.Imperative.IGetContextable`.

#### 68 — Se retiran tres contratos públicos `IThrowingEf*` y sus registros (2.0.0) ⚠️ **RUPTURA DE COMPILACIÓN**

De las ocho interfaces `IThrowingEf*` eliminadas, solo `IThrowingEfCreateRepository<T>`, `IThrowingEfUpdateRepository<T>` e `IThrowingEfDeleteRepository<T>` eran públicas. Las otras cinco eran `internal` y su retirada no requiere cambios en código consumidor.

```csharp
// ANTES
var repo = serviceProvider.GetRequiredService<IThrowingEfCreateRepository<Vino>>();
Vino creado = repo.Add(vino);

// AHORA
var repo = serviceProvider.GetRequiredService<IEfCreateRepository<Vino>>();
MlResult<Vino> creado = repo.TryAdd(vino);
```

Los ocho registros de la familia imperativa también se eliminaron. Como consumidor, cambia las tres interfaces públicas por las funcionales y adapta el manejo de excepciones al resultado `MlResult`; `IThrowingEf*` no es un renombrado mecánico.
Busca `IThrowingEf` y `Repositories.Imperative`, pero migra solo referencias a contratos públicos o usos de sus registros; descarta las cinco declaraciones `internal` y las menciones históricas.

#### 69 — Se retira el localizador estático de repositorios (2.0.0) ⚠️ **RUPTURA DE COMPILACIÓN**

`RegisterServices.GetRepository<TRepo>()` y el puente `[Obsolete]` `ResolveRepoFp<TRepo>()` desaparecen junto con el estado estático y `RegisterServices.Obsolete.cs`.

```csharp
// ANTES
var repo = RegisterServices.GetRepository<IEfRepository<Vino>>();

// AHORA
public class VinosService(IEfRepository<Vino> repo) { }
```

Sustituye la resolución por constructor injection de una interfaz funcional; no construyas otro `ServiceProvider` para resolver el repositorio.
Busca `RegisterServices.GetRepository` y `ResolveRepoFp`; ambos usos deben migrarse manualmente.

#### 70 — Los agregados comparten el `DbContext` inyectado (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Antes los colaboradores podían resolverse desde un proveedor secundario y recibir otro contexto; ahora las factorías de `EfCrudRepository` y `EfPagedRepository` reciben el mismo `TContext` del agregado.

```csharp
// ANTES
_repoReaderFp = RegisterServices.GetRepository<IEfReadRepository<T>>();

// AHORA
_repoReaderFp = CreateReader(dbContext);
```

Revisa subclases o pruebas que dependieran de `ChangeTracker` separados, de grafos de entidades aislados o de transacciones distintas. La compartición dentro del mismo ámbito es intencionada.
Detecta esos casos buscando subclases de `EfCrudRepository`/`EfPagedRepository`, `CreateReader`/`CreateWriter`, `ReferenceEquals` y aserciones sobre `ChangeTracker`.

---

#### 71 — `IEfRepository<T>` expone la unidad de trabajo (2.0.0) ⚠️ **CAMBIO DE INTERFAZ PÚBLICA**

El agregado funcional añade la propiedad `UnitOfWork`, ligada al mismo `DbContext` que usa el repositorio. Los constructores públicos de `EfCrudRepository<T, TContext>` y `EfPagedRepository<T, TContext>` se conservan; el cambio afecta a implementadores propios de `IEfRepository<T>` o `IEfPagedRepository<T>`.

```csharp
// ANTES
public interface IEfRepository<T> : IEfReadRepository<T>, IEfWriteRepository<T> { }

// AHORA
public interface IEfRepository<T> : IEfReadRepository<T>, IEfWriteRepository<T>
{
  IMlUnitOfWork UnitOfWork { get; }
}
```

Si implementas una de esas interfaces, añade una unidad de trabajo asociada al mismo contexto o usa los agregados de la librería. Busca `: IEfRepository<` y `: IEfPagedRepository<`; las clases derivadas de los agregados concretos heredan la implementación.

#### 72 — Las escrituras del repositorio requieren confirmación explícita (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Los 16 métodos síncronos y asíncronos de `TryAdd`, `TryUpdate` y `TryRemove` (incluidas las variantes por clave y `Range`) ya no ejecutan `SaveChanges`. El resultado válido indica que la operación quedó preparada en el `ChangeTracker`, no que ya esté persistida.

```csharp
// ANTES: TryAddAsync confirmaba por sí mismo.
await repo.TryAddAsync(pedido, token);

// AHORA: confirma explícitamente el contexto del agregado.
await repo.TryAddAsync(pedido, token)
      .BindAsync(added => repo.UnitOfWork.TryCommitAsync(token).MapAsync(_ => added));
```

Para varias escrituras atómicas, usa `repo.UnitOfWork.TryExecuteInTransactionAsync(...)`; el helper confirma una vez si el callback devuelve un resultado válido y revierte ante un fallo o excepción. Los métodos de `CrudServiceFp` mantienen la persistencia automática desde la perspectiva del consumidor porque ahora confirman explícitamente.
Busca `Try(Add|AddRange|Update|UpdateRange|Remove|RemoveRange)(Async)?\s*\(` en el código consumidor. Revisa cada llamada directa a un repositorio: debe terminar en `UnitOfWork.TryCommit[Async]` o ejecutarse dentro de `TryExecuteInTransaction[Async]`. Los usos de `ICrudServiceFp` no requieren añadir un commit manual.

#### 73 — Las claves nulas se validan antes de formatearse (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Las sobrecargas sin mensaje personalizado de `TryFind[Async]` construían el texto de no encontrado llamando a `FormatCompositeKey` antes de ejecutar la guarda. Las rutas por clave de `TryUpdate[Async]` y `TryRemove[Async]` tenían el mismo riesgo. Pasar explícitamente un arreglo `null` lanzaba `ArgumentNullException` desde `Count()` y no devolvía `MlResult`.

```csharp
// ANTES: el consumidor recibe una excepción.
try { repository.TryFind((object[])null!); }
catch (ArgumentNullException) { /* el test fijaba la excepción directa */ }

// AHORA: el consumidor recibe un resultado fallido.
MlResult<T> result = repository.TryFind((object[])null!);
Assert.True(result.IsFailure);
```

**Qué revisar en tu código:** esta corrección no requiere cambiar llamadas válidas. Actualiza tests que esperaban una excepción para un arreglo de claves nulo: ahora deben afirmar `IsFailure` y revisar los detalles del error.

Busca en el proyecto consumidor:

```regex
TryFind(?:Async)?\s*\([^;\n]*null|TryUpdate(?:Async)?\s*\([^;\n]*null|TryRemove(?:Async)?\s*\([^;\n]*null
```

Revisa las coincidencias que pasen `null` como arreglo `params` y sustituye la aserción de excepción por la aserción del resultado fallido. No cambies claves válidas ni mensajes personalizados.

#### 74 — Las lecturas síncronas materializan dentro de `MlResult` (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

`TryGetData` y `TryAll` devolvían un `IEnumerable<T>` respaldado por una consulta EF diferida. El `MlResult` podía ser válido aunque la traducción o la ejecución SQL fallaran después, al enumerar fuera del límite funcional. Ahora la lectura síncrona materializa durante la operación protegida y devuelve `Fail` si la consulta falla.

```csharp
// ANTES: el resultado parecía válido; la ejecución podía fallar al enumerar.
var result = repository.TryGetData(filter);
Assert.True(result.IsSuccess);
Assert.Throws<InvalidOperationException>(() => result.GetValueOrThrow().ToList());

// AHORA: el error de consulta queda dentro de MlResult.
var result = repository.TryGetData(filter);
Assert.True(result.IsFailure);
```

**Qué revisar en tu código:** `TryGetData`/`TryAll` siguen devolviendo `IEnumerable<T>`, pero el resultado deja de ser una consulta componible o re-ejecutable y pasa a contener datos materializados. Si dependías de diferir la lectura, enumerarla varias veces para volver a consultar o consumir un conjunto sin límite, usa filtros/paginación o una API específica de consulta. La materialización ocupa memoria proporcional al resultado.

Busca todas las llamadas y los usos que esperan composición o enumeración diferida:

```regex
TryGetData(?:Async)?\s*\(|TryAll(?:Async)?\s*\(|\.AsQueryable\s*\(|IQueryable\s*<
```

Para cada coincidencia de `TryGetData`/`TryAll`, comprueba si el consumidor compone otra consulta, enumera más de una vez o recibe un conjunto potencialmente grande. Ajusta esos casos a filtros/paginación. Actualiza tests que esperan el fallo durante `foreach`: ahora el resultado de la llamada ya es `Fail`.

#### 75 — Nueva lectura ordenada de una sola fila en EFCore (2.0.0) ✅ **ADITIVA**

Se añade `IEfOrderedReadRepository<T>.TryGetLastBy[Async]` sin alterar `TryGetLast[Async]`. El selector es obligatorio; `Ascending` elige el máximo y `Descending` el mínimo. La clave primaria EF, incluidas todas las propiedades de una clave compuesta, desempata en el mismo sentido. La consulta usa `FirstOrDefault[Async]` y el proveedor limita el resultado a una fila.

```csharp
var ordered = provider.GetRequiredService<IEfOrderedReadRepository<Order>>();
var result = await ordered.TryGetLastByAsync(x => x.CustomerId == customerId,
                                              x => x.CreatedAt,
                                              SortDirection.Ascending, token);
```

**Qué revisar:** no hay migración para llamadas existentes. Si necesitas seleccionar una única fila sin cargar todas las coincidencias, inyecta la interfaz nueva y elige explícitamente selector y dirección. Una entidad sin clave primaria EF devuelve `Fail`.

#### 76 — La paginación ahora aplica un orden total (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Antes, omitir `orderByField` dejaba `Skip`/`Take` sin `ORDER BY`; un selector no único tampoco determinaba el orden entre empates. Ahora la clave primaria EF se usa como orden por defecto o como desempate para cada propiedad de la clave compuesta, en el mismo sentido que `SortDirection`. Si EF no informa clave primaria, la paginación devuelve `Fail` en vez de prometer estabilidad. Las anotaciones NRT también reflejan que filtro y selector son opcionales; no cambia la firma binaria.

**Qué revisar:** las páginas existentes pueden contener filas distintas y las entidades keyless ya no se pueden paginar con este repositorio. Revisa aserciones de contenido paginado, snapshots y entidades configuradas con `HasNoKey`; si la consulta keyless necesita paginación, define una clave EF adecuada o usa una consulta propia. Las llamadas que omitían selector ahora quedan documentadas como válidas para entidades con clave.

#### 77 — Los parámetros genéricos de entidad se llaman `TEntity` en EFCore (2.0.0)

Los contratos y miembros públicos de EntityFrameworkCore que representan entidades, incluidos `AddOofpRepositories` y `PrivateOrderBy`, usan ahora `TEntity` en vez de `T`. La aridad, restricciones y firmas binarias no cambian; las llamadas C# no se editan. Sí cambia el nombre visible en metadatos: `typeof(IEfReadRepository<>).GetGenericArguments()[0].Name` devuelve `TEntity`, no `T`.

**Qué revisar:** no hagas un reemplazo global de `T`. Busca código que inspeccione el nombre del parámetro genérico y actualiza solo las comprobaciones que esperen exactamente `T`.

Busca posibles inspecciones de reflexión:

```regex
GetGenericArguments\s*\(|GenericTypeArguments|IsGenericParameter
```

Revisa cada coincidencia y cambia la expectativa de nombre de `T` a `TEntity` solo si se refiere a un tipo de entidad de `MoralesLarios.OOFP.EntityFrameworkCore`.

#### 78 — Los clientes REST ya no reciben un logger que no usan (2.0.0)

`RestClientFp<TDto>`, `RestClientFp<TRequest, TResponse>`, `CompositeKeyRestClientFp<TDto>` y `CompositeKeyRestClientFp<TRequest, TResponse>` ya no aceptan `ILogger<>` en sus constructores. Ninguna de las cuatro clases lo utilizaba. El registro con `AddRestClient` no cambia: solo se deben adaptar subclases o instanciaciones manuales.

```csharp
// ANTES
public sealed class OrdersClient(ILogger<OrdersClient> logger,
                 IHttpApiInvoker invoker,
                 ServiceKey clientName)
  : RestClientFp<OrderDto>(logger, invoker, clientName);

// AHORA
public sealed class OrdersClient(IHttpApiInvoker invoker, ServiceKey clientName)
  : RestClientFp<OrderDto>(invoker, clientName);
```

**Qué revisar:** elimina el argumento `ILogger<>` de cada constructor base y de sus clases derivadas. No retires el logger del servicio consumidor si lo utiliza para sus propias trazas. Los registros `AddRestClient` no requieren cambios.

Busca las clases base y llamadas explícitas:

```regex
RestClientFp<|CompositeKeyRestClientFp<|ILogger<\s*(?:RestClientFp|CompositeKeyRestClientFp)
```

Revisa cada subclase o llamada manual; la migración es `CS1729` si se mantiene el argumento antiguo. La firma retirada es la del constructor público de esas clases.

#### 79 — Parámetros de los puentes de longitud y avisos corregidos (2.0.0)

Los ocho parámetros públicos de seis puentes `[Obsolete(…, false)]` de `ValueObjects` corrigen la
errata `lenght`. Los nombres de los métodos puente se conservan; las llamadas posicionales también
conservan su compilación y siguen mostrando `CS0618`.

| Método puente | Antes | Ahora |
| --- | --- | --- |
| `StringLengthBetween.FromStringLenght` | `minLenght`, `maxLenght` | `minLength`, `maxLength` |
| `StringMaxLength.FromStringLenght`, `StringMinLength.FromStringLenght` | `lenght` | `length` |
| `IntBetween.FromIntLenght` | `minLenght`, `maxLenght` | `minLength`, `maxLength` |
| `IntLessThan.FromIntLenght`, `IntMoreThan.FromIntLenght` | `lenght` | `length` |

Además, los avisos de los tres puentes de longitud de cadena ahora recomiendan `CreateFromLength`,
que existe y coincide con el cuerpo del puente; antes indicaban `FromStringLength`, que no existe.

```csharp
// ANTES
StringLengthBetween.FromStringLenght(value, minLenght: 1, maxLenght: 8);

// AHORA
StringLengthBetween.FromStringLenght(value, minLength: 1, maxLength: 8);
```

**Qué hacer:** si llamas a un puente de longitud con argumentos nombrados, cambia solo las etiquetas del argumento. No renombres el método puente ni cambies llamadas posicionales. Para migrar al API vigente, sustituye el puente completo por `CreateFromLength` o `CreateFromIntLength`.

Busca las etiquetas antiguas en el código consumidor:

```regex
(?:minLenght|maxLenght|lenght)\s*:
```

Revisa cada coincidencia y corrige la etiqueta según el método. Los tres avisos de cadena deben decir `CreateFromLength`; no los cambies a `FromLength`, cuyo contrato devuelve `MlResult<T>` y no es equivalente al puente que lanza.

#### 80 — Los rangos de paginación reflejan los valores admitidos (2.0.0)

Antes, los rangos de `PageRequest` y `PagedResult<T>` eran imposibles (`minimum = 0`, `maximum = int.MinValue`) o se aplicaban a parámetros del constructor en vez de propiedades. `Validator.TryValidateObject` rechazaba páginas válidas. Ahora `PageNumber` usa `[1, int.MaxValue]`, `PageSize` usa `[1, PageRequest.MaxPageSize]` (máximo 1000) y `PagedResult<T>.TotalCount` usa `[0, int.MaxValue]`. Los valores de página y tamaño se normalizan antes de validar; `MaxPageSize` es una constante pública nueva.

```csharp
// ANTES: un rango imposible hacía fallar cualquier valor validado.
[Range(0, int.MinValue)]

// AHORA: el rango coincide con la propiedad normalizada.
[Range(1, PageRequest.MaxPageSize)]
```

**Qué revisar:** si tus tests o validadores llaman a `Validator.TryValidateObject` sobre `PageRequest` o `PagedResult<T>`, actualiza las expectativas: páginas válidas pasan, `PageSize` se limita a 1000 y `TotalCount = 0` es válido, mientras que un total negativo falla. No cambian las firmas de los constructores ni el comportamiento de paginación.

Busca el uso de estos contratos y de DataAnnotations:

```regex
PageRequest|PagedResult\s*<|Validator\.TryValidateObject|RangeAttribute
```

Revisa coincidencias que validen los records o reflejen sus atributos. `MaxPageSize` es aditivo; no reemplaces rangos ni límites propios del consumidor sin comprobar su intención.

#### 81 — Los mensajes de `HttpApiInvoker` cierran el nombre genérico (2.0.0)

Tres mensajes de log mostraban el nombre del método genérico incompleto: `DeleteByIdAsync<T`,
`PostAsync<T` y `ActionEmptyAsync<T`. Ahora incluyen el `>` de cierre. No cambia ninguna firma,
resultado HTTP ni flujo de control; solo cambia el texto emitido al logger.

```csharp
// ANTES
$"{nameof(PostAsync)}<{typeof(T).Name}"

// AHORA
$"{nameof(PostAsync)}<{typeof(T).Name}>"
```

**Qué revisar:** si tests, filtros o snapshots comparan literalmente estos mensajes, actualiza el
valor esperado para incluir `>`. No hay cambios en llamadas ni en la API pública.

Busca los nombres afectados en el consumidor o en sus tests de logs:

```regex
(?:DeleteByIdAsync|PostAsync|ActionEmptyAsync)<[^>\r\n]*
```

Revisa coincidencias que procedan de los mensajes de `HttpApiInvoker`; descarta usos de código C# o
mensajes independientes de la biblioteca.

#### 82 — Los errores de validación y de clave compuesta explican qué hacer (2.0.0) ⚠️ **RUPTURA SILENCIOSA**

Dos mensajes visibles al consumidor cambian. El error al crear un validador ahora explica que no
pudo instanciarse y pide registrarlo o proporcionar una instancia. El error de clave compuesta deja
de filtrar el nombre interno `pkFields` y describe los valores separados por comas.

```text
ANTES: Problems with automatic create instance of CustomerValidator
AHORA: The validator 'CustomerValidator' could not be created automatically. Register it in the service container or provide an instance explicitly.

ANTES: 1,abc not be extract values of pkFields. Ids string array not converted to pkFields. ex: ...
AHORA: The key values '1,abc' could not be parsed as a comma-separated primary key. ...
```

**Qué revisar:** si tests, snapshots o clientes analizan literalmente estos errores, actualiza sus
expectativas. El error de clave sigue incorporando el detalle de la excepción.

Busca las rutas de emisión y las expectativas anteriores:

```regex
ValidateWithFluentValidation|BuildKeyParseErrorMessage|Problems with automatic create instance|not be extract values of pkFields
```

Revisa las coincidencias que comparen el texto completo y actualízalas a la nueva redacción. No
cambian las firmas de los métodos ni el resultado de validación.

#### 83 — Las lecturas EFCore toleran detalles not-found nulos (2.0.0)

Los overloads de lectura que aceptan `MlErrorDetails notFoundErrorDetails` podían recibir `null!`.
Cuando la consulta no encontraba una entidad, `FailIfNull[Async]` producía un `MlResult` fallido cuyo
`FailureDetails` también era `null`, de modo que cualquier consumidor que inspeccionara los errores
podía fallar después con `NullReferenceException`. Ahora se usa un mensaje fallback cuando los
detalles personalizados son nulos; si se proporcionan detalles, se conservan sin cambios.

```csharp
// ANTES: IsFailure era true, pero TryGetErrors devolvía null.
var result = await repository.TryGetLastAsync(filter, notFoundErrorDetails: null!);

// AHORA: el resultado fallido siempre contiene un MlErrorDetails utilizable.
var result = await repository.TryGetLastAsync(filter, notFoundErrorDetails: null!);
result.TryGetErrors(out var details); // true y details no es null
```

**Qué revisar:** normalmente no hay que cambiar llamadas. Si alguna pasaba explícitamente `null`
como detalle not-found, ahora recibirá el mensaje fallback (la misma semántica que el overload sin
detalles) en vez de un fallo malformado. Las firmas públicas no cambian.

Busca las llamadas y los tests relevantes:

```regex
Try(?:Find|First|GetLast|GetLastBy)(?:Async)?\s*\(|notFoundErrorDetails\s*:\s*null
```

Revisa únicamente las coincidencias que usen el overload con detalles personalizados y pasen `null`;
confirma que el resultado sigue siendo fallido y que `TryGetErrors` entrega detalles no nulos.

#### 84 — Los paquetes OOFP 2.0.0 requieren .NET 11

Los paquetes de la 2.0.0 ya no incluyen activos para `net8.0`, `net9.0` ni `net10.0`. Un consumidor
que mantenga uno de esos TFM recibirá `NU1202` al restaurar; no basta con actualizar solo el proyecto
que contiene la referencia directa a OOFP.

```xml
<!-- ANTES -->
<TargetFramework>net8.0</TargetFramework>

<!-- AHORA -->
<TargetFramework>net11.0</TargetFramework>
```

**Qué hacer:** actualiza a `net11.0` todos los proyectos .NET del consumidor (producción, pruebas,
muestras y herramientas), incluidos los que solo los referencian mediante `ProjectReference`.
Actualiza las dependencias Microsoft a versiones 11.x compatibles, el SDK fijado en `global.json`,
CI y las imágenes de contenedor que sigan una versión anterior. Comprueba que el entorno dispone del
SDK 11 antes de continuar. Verifica que el hardware de destino cumple las nuevas bases (x86/x64
requiere x86-64-v2; Windows Arm64 requiere LSE) y revisa las rupturas .NET 11 aplicables al
consumidor, en especial E/S síncrona de Cosmos, streams de compresión vacíos, validación TAR/ZIP y
excepciones no controladas de `BackgroundService`.

**Cómo detectarlo:** busca `TargetFramework`, `TargetFrameworks`, `net8.0`, `net9.0`, `net10.0` y
`NU1202` en todos los proyectos, props, configuración de CI y restore logs. No dejes TFM anteriores
ni omitas proyectos de tests, muestras o herramientas.

#### 85 — `Shared` deja de arrastrar `ValueObjects` como dependencia transitiva

En 1.x, `MoralesLarios.OOFP.Internals` declaraba una referencia de paquete a `MoralesLarios.OOFP.ValueObjects`. Al fusionarse `Internals` en `Shared`, la 2.0.0 retiró esa arista para que `Shared` no dependa de otra biblioteca.

**Qué hacer:** si el consumidor usa tipos de `MoralesLarios.OOFP.ValueObjects`, añade una referencia directa al paquete en cada proyecto que los use. No añadas la referencia si solo consumes `Shared.Pagination` o `Shared.Web`.

**Cómo detectarlo:** busca los `using`/nombres cualificados de ValueObjects y las referencias a Internals/Shared:
```regex
using\s+(global::)?MoralesLarios\.OOFP\.ValueObjects|MoralesLarios\.OOFP\.ValueObjects
PackageReference\s+Include="MoralesLarios\.OOFP\.(Internals|Shared)"
```
Por cada proyecto con usos de ValueObjects, confirma que declara el paquete directamente y no depende de la transitividad de Internals/Shared.

**Ruptura de compilación/restauración:** afecta solo a consumidores que usaban tipos de ValueObjects sin declarar su paquete.

#### 86 — `MapAlways` devuelve un fallo ante un delegado nulo

En 1.x, `MapAlways` y sus variantes invocaban directamente el delegado; si era `null`, escapaba `NullReferenceException`. En 2.0.0 devuelven un `MlResult` fallido con el mensaje estándar `'<nombre del parámetro>' cannot be null.`. Las firmas no cambian.

**Qué hacer:** busca los usos de `MapAlways` cuyo delegado pueda ser nulo y los tests que esperaban `NullReferenceException`. Valida el delegado antes de llamar o trata el `MlResult` fallido; elimina la expectativa de excepción accidental.

**Cómo detectarlo:**
```regex
MapAlways(?:Async)?|(?:funcAlways|funcAlwaysAsync)\s*=\s*null|NullReferenceException
```
Revisa cada coincidencia: actualiza solo los casos que pasaban un delegado nulo o fijaban la excepción anterior.

**Ruptura silenciosa:** una llamada con delegado nulo compila igual, pero ahora devuelve un resultado fallido en vez de lanzar.

#### 87 — `GetValueOrThrow` usa una excepción propia con detalles

En 1.x, `SecureValidValue[Async]` lanzaban `InvalidProgramException` al acceder a un fallo. En 2.0.0, `GetValueOrThrow[Async]` y los puentes `SecureValidValue[Async]` lanzan `MlResultFailureException`, derivada de `InvalidOperationException`, y exponen el `MlErrorDetails` en `ErrorDetails`. El mensaje por defecto y las firmas se conservan.

**Qué hacer:** si capturabas específicamente `InvalidProgramException`, cambia el filtro a `MlResultFailureException`; lee `ex.ErrorDetails` para recuperar los errores originales. Los catches de `InvalidOperationException` siguen capturando la excepción nueva.

**Cómo detectarlo:** busca `catch\s*\(\s*InvalidProgramException|GetValueOrThrow(?:Async)?|SecureValidValue(?:Async)?`. Revisa solo los catches asociados a estas llamadas y actualiza los tests que afirmaban el tipo anterior.

**Ruptura silenciosa:** las llamadas compilan igual, pero un `catch (InvalidProgramException)` deja de capturar el fallo.

#### 88 — Los fallos sin errores reciben un error predeterminado

En 1.x, `Fail(new MlErrorsDetails())` podía producir `IsFailure == true` con `Errors` vacío, y `ToString()` de detalles sin errores ni metadatos devolvía `string.Empty`. En 2.0.0, toda fábrica de fallo sin errores añade `The MlResult failed without error details.` y conserva los metadatos; `MlErrorDetails.ToString()` devuelve ese mismo texto cuando no hay errores ni metadatos.

**Qué hacer:** revisa las comprobaciones que esperaban una colección vacía después de `Fail` o una cadena vacía de `ToString()`. Trata el error predeterminado como cualquier otro error; los metadatos existentes se conservan.

**Cómo detectarlo:** busca `Fail(?:Async)?(?:<[^>]+>)?\s*\(|new\s+MlErrors?Details\s*\(\s*\)|ToString\(\)`. Actualiza solo las expectativas que dependían de un fallo sin mensajes o de una representación vacía.

**Ruptura silenciosa:** las firmas no cambian, pero los fallos vacíos ahora contienen un `MlError` y la representación vacía deja de serlo.

#### 89 — `TryGetMetadata` informa la razón de una búsqueda fallida

2.0.0 añade `TryGetMetadata<T>(key, out value, out MlMetadataLookupFailureReason)`. Devuelve `None` al encontrar el valor; ante un fallo distingue `NullKey`, `KeyNotFound`, `NullValue` y `TypeMismatch`. El overload existente de dos parámetros conserva su firma y sigue devolviendo `false` para esos fallos.

**Qué hacer:** no cambies las llamadas existentes. Si necesitas reaccionar de forma distinta a cada causa, usa el overload nuevo y discrimina por `failureReason`.

**Cómo detectarlo:** busca `TryGetMetadata(?:<[^>]+>)?\s*\(`. Inspecciona los casos donde el consumidor quiera distinguir una clave ausente, un valor nulo y un tipo incorrecto; adopta el overload nuevo solo en esos casos.

**Compatibilidad:** aditiva; no altera el comportamiento ni la resolución de overloads existente.

#### 90 — El cuerpo HTTP remoto deja de incluirse por defecto

En 1.x, `ReadErrorDescriptionAsync` incluía por defecto el cuerpo de una respuesta HTTP fallida, también cuando el error se propagaba desde `HttpApiInvoker`. En 2.0.0, `IncludeResponseBodyInErrors` empieza en `false` y la descripción incluye `[Contenido del error omitido por configuración]`. Para volver al comportamiento anterior, el consumidor debe establecer explícitamente `MlResponseWebExtensions.IncludeResponseBodyInErrors = true` al iniciar.

**Qué hacer:** revisa las aserciones o consumidores que extraían datos del cuerpo remoto desde el mensaje de error. Si necesitas esos datos, habilita explícitamente la bandera y aplica tus controles de privacidad.

**Cómo detectarlo:** busca `IncludeResponseBodyInErrors|ReadErrorDescriptionAsync|Detalle error`. Revisa comparaciones literales del mensaje y cualquier parseo del cuerpo incluido.

**Ruptura silenciosa:** las llamadas compilan igual, pero el cuerpo remoto deja de aparecer en el texto de error por defecto.

#### 91 — Retirada de los overloads de cabeceras sobre `HttpClient`

En 1.x, `AddHeader[Async]`, `AddIntHeader[Async]`, `AddPageNumberHeader[Async]`, `AddPageSizeHeader[Async]`, `AddPaginationHeaders[Async]` e `InternalAddPagInfoAsync` mutaban `HttpClient.DefaultRequestHeaders`. Esos miembros no se distribuyen en la versión final `2.0.0`; usa las extensiones de `HttpRequestMessage`, que limitan las cabeceras a una sola petición.

**Qué hacer:** crea un `HttpRequestMessage` por llamada y migra los diez overloads a las extensiones equivalentes sobre ese mensaje. Si derivabas de `HttpApiInvoker` y llamabas a `InternalAddPagInfoAsync`, construye la petición con `BuildPagedRequest`.

**Cómo detectarlo:** busca `(?:AddHeader|AddIntHeader|AddPageNumberHeader|AddPageSizeHeader|AddPaginationHeaders)Async?\s*\(|InternalAddPagInfoAsync` y usos de `HttpClient.DefaultRequestHeaders`. Reemplaza cada mutación por la variante `HttpRequestMessage`/`BuildPagedRequest` y verifica que dos peticiones consecutivas con valores distintos no se contaminan.

**Ruptura de compilación:** las llamadas antiguas fallan porque los overloads `HttpClient` y el helper protegido no existen en la versión final.

#### 92 — Los identificadores REST se codifican como segmentos

En 2.0.0, los clientes OOFP dejan de interpolar identificadores directamente en la URL. Cada ID simple se
codifica para ocupar un segmento: ASP.NET Core consume una capa de percent-encoding al enlazar la ruta y el
controlador decodifica el valor restante antes de convertirlo. Por eso el escape simple aparece en dos capas.

```http
Antes: GET /id-str/uno/dos
Ahora: GET /id-str/uno%252Fdos
```

Para claves compuestas, `MlCompositeKey.Separator` es la coma literal: cada componente se escapa primero, se
unen con la coma y se escapa una vez más el segmento exterior.

```http
Antes: /id-str/ACME,SL,42
Ahora: /id-str/ACME%252CSL%2C42
Valor ligado por ASP.NET: ACME%2CSL,42
```

El controlador divide por la coma literal y después decodifica cada componente. No decodifiques la clave
compuesta completa antes de partirla: `ACME%2CSL,42` se convertiría en tres componentes.

**Qué hacer:** si usas los `RestClientFp` / `CompositeKeyRestClientFp` incluidos, pasa los valores originales,
sin pre-escaparlos; el cliente construye la ruta. Si construyes URLs manualmente, reproduce las dos capas y
revisa cualquier implementación propia de `IRestClientFp`, subclase de `RestClientFp` que sobrescriba métodos
por ID o derivada de `CompositeKeyRestClientFp`.

**Cómo detectarlo:** busca llamadas de clientes por ID, composición de claves y URLs literales:

```regex
RestClientFp<|CompositeKeyRestClientFp<|id-str/|GetByIdAsync\s*\(|PutByIdAsync\s*\(|DeleteByIdAsync\s*\(|ParseKeyValues\s*\(|string\.Join\s*\(\s*['\"]
```

Actualiza las expectativas de rutas en tests, mocks y snapshots. Confirma que `/`, `?`, `#`, espacios, `%`, `+`,
comas, acentos y componentes vacíos llegan como un único ID o como los componentes previstos.

**Compatibilidad:** ruptura silenciosa; el código compila, pero cambia el valor de la URL y el texto que recibe el controlador para identificadores con caracteres reservados. Los IDs con `/` dejan de producir segmentos de ruta adicionales.

#### 93 — `filter` pasa al segundo parámetro de la paginación EFCore

En `IEfPaginator<TEntity>`, `EfPagedRepository<TEntity, TContext>` y `EfPagedReadRepository<TEntity, TContext>`, los métodos `TryGetDataPagination[Async]` reciben ahora `filter` inmediatamente después de `paginationInfo`; `orderBy` y `orderByField` quedan detrás. En la variante asíncrona, `ct` sigue al final.

```csharp
// Antes
TryGetDataPagination(paginationInfo, orderBy, orderByField, filter);
TryGetDataPaginationAsync(paginationInfo, orderBy, orderByField, filter, ct);

// Ahora
TryGetDataPagination(paginationInfo, filter, orderBy, orderByField);
TryGetDataPaginationAsync(paginationInfo, filter, orderBy, orderByField, ct);
```

**Qué hacer:** cambia las implementaciones propias de `IEfPaginator<TEntity>` y reordena los argumentos posicionales de todas las llamadas. Las llamadas que usan etiquetas de argumento (`filter:`, `orderBy:`, `orderByField:` y `ct:`) pueden conservarlas.

**Cómo detectarlo:** busca `TryGetDataPagination(?:Async)?\s*\(`. Inspecciona las implementaciones de `IEfPaginator<TEntity>` y cada llamada; cuando haya argumentos posicionales, el segundo debe ser el filtro, seguido por dirección y selector. Compila también proyectos consumidores que implementen la interfaz.

**Compatibilidad:** ruptura de compilación y binaria. Los argumentos posicionales en el orden anterior dejan de compilar; los ensamblados ya compilados solicitan la firma antigua y no encontrarán el método con la nueva firma.

#### 94 — `EnsureFp` completa las variantes `Async` de sus validaciones

La API añade 172 sobrecargas `Async` para las validaciones públicas de `EnsureFp` que carecían de ellas, incluidas las familias de tipos, cadenas, números, colecciones y agregación. Cada tarea se completa inmediatamente al delegar en su validación síncrona; no cambia el resultado ni introduce E/S asíncrona.

**Qué hacer:** nada obligatorio. Si quieres encadenar una validación síncrona como tarea, puedes usar su variante `Async` y esperarla.

**Cómo detectarlo:** busca `EnsureFp\.\w+\s*\(` y revisa solo los casos donde quieras adoptar explícitamente la variante `Async`; no se requiere migrar las llamadas existentes.

**Compatibilidad:** aditiva y sin cambios de comportamiento para las llamadas existentes. Las nuevas sobrecargas tienen menor prioridad para conservar la resolución de las variantes `Async` que ya existían.

#### 95 — `ExecSelf` se renombra a `Tap`

La familia completa pasa a usar `Tap*` y `TryTap*`, con `MlResultTapExtensions` como contenedor canónico. Los métodos antiguos y los contenedores intermedios se retiraron sin puentes en la versión final `2.0.0`. No cambia la semántica de las acciones ni el resultado devuelto.

**Qué hacer:** renombra las llamadas de extensión `ExecSelf*` a `Tap*` y `TryExecSelf*` a `TryTap*`. Si el código invoca métodos de forma estática, actualiza el contenedor a `MlResultTapExtensions`; elimina las referencias a `MlResultActionsExecSelf` y `MlResultExecSelfExtensions`.

**Cómo detectarlo:** busca `\b(?:Try)?ExecSelf\w*\s*\(` y referencias a `MlResultActionsExecSelf` o `MlResultExecSelfExtensions`, incluidas cadenas de reflexión y `using static`. Migra cada coincidencia antes de compilar el consumidor.

**Compatibilidad:** no hay puentes ni aliases de esos nombres en `2.0.0`; las llamadas antiguas producen errores de compilación.

## Fase 4 — Compilar y resolver iterativamente

1. ```powershell
   dotnet build --nologo
   ```
2. **Resuelve primero los errores `CS0246` (tipo no encontrado) y `CS0234`** (no existe en el namespace):
   casi siempre es un `using` olvidado de la Fase 2 o un tipo que cambió de nombre en la Fase 3.
3. Luego los **`CS0117`/`CS1061`** (el miembro no existe): renombrado de método o propiedad pendiente.
4. Repite build + corrección hasta `0 errores`. **Si tras 5 iteraciones siguen apareciendo errores nuevos,
   detente y pide instrucciones al usuario** en lugar de seguir probando a ciegas.
5. **No silencies errores** con `#pragma warning disable`, `dynamic`, casts forzados ni `!`. Si no sabes cómo
   migrar algo, déjalo marcado con `// TODO: OOFP 2.0 — revisar` y repórtalo.

### 4.1 Comprobar que no quedan referencias heredadas

La versión final `2.0.0` no distribuye puentes `[Obsolete]` ni aliases de compatibilidad; las
referencias antiguas deben migrarse antes de completar la actualización.

Un `CS0618` no es una señal de que exista un puente de OOFP: comprueba el símbolo y su ensamblado,
y no suprimas el aviso globalmente. La migración de OOFP no admite un modo gradual basado en aliases.

> Los métodos del ciclo de vida y `ResolveRepoFp`/`GetRepository` también se retiraron; migra a
> inyección de dependencias según el punto **69**.

```powershell
    dotnet build --nologo /p:WarningLevel=4
```

**Resuelve todos los errores** (`CS0246`, `CS0117`, `CS0103`, `CS1061` y equivalentes): sustitúyelos
por la API vigente, no por aliases recreados.

> 💡 Para detectar las referencias heredadas, aplica el barrido del punto **96** en la Fase 5 antes
de cerrar la migración. No elimines atributos `[Obsolete]` propios del consumidor ni de terceros
que no pertenezcan a `MoralesLarios.OOFP`.

---

## Fase 5 — Verificación

1. **Compilación limpia**:
  Antes, confirma en todos los `.csproj` y propiedades centralizadas que cada proyecto .NET apunta a
  `net11.0`, incluidos los que no estén dentro de la solución y los proyectos de herramientas.
   ```powershell
   dotnet build --nologo
   ```
   Objetivo: `0 Error(s)` y `0` avisos `CS0618`/`CS0619`.
2. **Tests**:
   ```powershell
   dotnet test --nologo
   ```
   Compara con la línea base de la Fase 0. Si algún test que pasaba ahora falla, **investígalo**: lo más
   probable es un cambio semántico de la sección 3.2 (fechas con cultura invariante, factorías, nulabilidad)
   o un cambio de comportamiento de la sección 3.3 (URL, cabeceras de paginación, `Location`, `type` de
   `ProblemDetails`, `TotalCount` y orden de las consultas paginadas).
3. **Barrido final de nombres antiguos**. Busca en todo el código que no quede ningún nombre 1.x:
   ```
   MoralesLarios.OOFP.WebApi|MoralesLarios.OOFP.WebControllers|MoralesLarios.OOFP.WebServices
   MoralesLarios.OOFP.HttpClients|MoralesLarios.OOFP.EFCore|MoralesLarios.OOFP.Internals
   MoralesLarios.OOFP.Utilities|MoralesLarios.OOFP.Extensions.Loggers|MoralesLarios.OOFP.ValueObjects.IO
   NullToFailed|EmptyToFailed|BoolToResult|SecureValidValue|FusionFailErros|FusionErrosIfExists
   MlErrorsDetails|MlResultActions|MlProblemsDetails|MlActionResults|MlResultWebExtensions
   IsValid|IsFail|ErrorsDetails|Projection|ProjectionSplit|ProjectionWhile
   IGenServiceFp|GenServiceFp|SimpleMlControllerBase|SimpleMlComplexPkControllerBase
   SimpleMlCacheControllerBase|PkParameterAttribute|PerControllerOutputCachePolicy
   IGenClientFp|GenClientFp|GenComplexClientFp|IHttpClientFactoryManager|HttpClientFactoryManager
   CallRequestParamsInfo|CallRequestPaginationParamsInfo|GetHttpClientFactoryKey
   PaginationInfo|PaginationResultInfo|IWrapperIO|WrapperIO|IMlConfigManager|MlConfigManager
   IEFRepo|EFRepo|IEFPaginatorFp|MlFile|MlDirectory|ExistsFile|ExistDirectory
   MlValidableFp|FluentValidationsValidator|IntNotNegative|DecimalNotNegative|DoubleNotNegative
   RangeEnumValueObject|StringBetweenLength|LogMlResultFinal|ChangeReturnResultAlwais
   ```
   ⚠️ Algunos (`IsValid`, `Value`, `Name`, `Key`, `Empty`, `OrderBy`, `Combine`, `Do`) son palabras muy comunes:
   revisa cada coincidencia a mano y **descarta las que no provengan de la librería**.
4. **Revisión de los cambios de comportamiento (sección 3.3)**. Busca y revisa a mano:
   ```
   PackageReference Include="Microsoft.AspNetCore.Mvc.Core"
   SetHeaderPageNumber|SetHeaderPageSize|AddPageNumberHeader|AddPageSizeHeader
   DefaultRequestHeaders
   netalpunto|puntonetalpunto
   TotalCount|ToResponseErrorsDescription|ReadErrorDescription
   ```
   Y, si actualizas a la **2.1.1** o posterior, busca además (punto 38):
   ```
   DEFAULT_ERROR_MESSAGE|DEFAULT_EX_ERROR_MESSAGE|NOT_FOUND_KEY|PARAM_NAME_KEY
   FAILED_INDEXES_KEY|EXPECTED_KEY|EX_DESC_KEY|VALUE_KEY
   Ex(s) details exceptions|More info in Ex Details|Not right value
   using static MoralesLarios.OOFP.Helpers.Constants
   new ErrorMessage(|Types.Errors.ErrorMessage|ErrorMessage(
   ```
   Y, para el punto 40 (metadatos de `MlErrorDetails`), busca además:
   ```
   "Ex1"|"Ex2"|'Ex1'|'Ex2'|StartsWith("Ex")|StartsWith('Ex')
   Metadata\[|\.Details\[|Metadata\.ContainsKey|Metadata\.TryGetValue|Metadata\.Add\(
   AddMetadataRange|AddMetadataOrThrow|AddValueMetadata|AddValueDetailIfFail
   \.Merge\(|GetDetail<|GetMetadataValue<|GetException
   ```
   Y, para el punto 42 (troceado de la clase `Extensions` del núcleo), busca además — solo si la
   usabas en forma **estática**, porque como extensión no rompe nada:
   ```
   Extensions\.(ToNullable|With|WithAsync|AppendExDetails|VoidToAsync|ToFuncTask)\(
   ```
   Cada coincidencia compila con `CS0618`; sustitúyela por la clase nueva o por la forma de extensión
   (ver el punto 42).
   Y, para el punto 44 (`LogMlResultIfFailWithExceptionAsync` sobre una `Task`), busca además:
   ```
   LogMlResultIfFailWithExceptionAsync
   ```
   ⚠️ Revisa **solo** las coincidencias cuyo receptor sea una expresión de tipo
   `Task<MlResult<T>>` (sin `await` delante) con un constructor de mensaje de **dos** parámetros:
   esa sobrecarga **no registraba nada** antes de la 2.2.0 y ahora sí registra.
   Y, para los puntos 45 a 49 (nomenclatura y mensajes de `MoralesLarios.OOFP.Logging`), busca además:
   ```
   validBuilMessage:|faildMessage:
   MyMethodFinalLog
   Extensions.MyMethodFinalLog|Logging.Extensions|typeof(Extensions)
   done correctly|Error when
   ```
   ⚠️ Los dos primeros solo rompen la compilación si los pasabas como **argumento con nombre**
   (con los dos puntos detrás): un argumento **posicional** compila sin tocar nada. El último barrido
   localiza los tests, los *snapshots* y los filtros de log que fijaban el **texto** de los mensajes que
   construye la librería, que ahora están **en inglés** y sin el `Error` duplicado.
   Y, para el punto 50 (`IsEnabled` antes de construir el mensaje), busca además:
   ```
   validBuildMessage|failBuildMessage|Mock<ILogger|IsEnabled
   ```
   ⚠️ Revisa **cada** constructor de mensaje buscando **efectos colaterales** (contadores,
   métricas, escrituras en caché, consumo de enumerables perezosos): con el nivel de log apagado
   **ya no se ejecutan**. Y revisa los `Mock<ILogger>` que no configuran `IsEnabled`: `Moq` devuelve
   `false` por defecto y esos dobles dejan de registrar.
   Y, para los puntos 51 y 52 (sobrecargas con `EventId` y con `ILogger<TCategory>`), busca además
   — **solo para limpiar**, porque ninguno de los dos rompe nada:
   ```
   LogMlResult.*\[\d+\]
   \(ILogger\)
   ```
   Y, para el punto 53 (familia `LogMlResult*Template`), busca además — **solo para limpiar**,
   porque es aditivo:
   ```
   LogMlResult\w*\(\s*\w+\s*,\s*\$"
   LogMlResult\w*\(\s*\$"
   ```
   Cada coincidencia es un mensaje **interpolado**: el dato acaba diluido dentro de la cadena y el
   destino no lo puede consultar como campo. Pásalo a `LogMlResult*Template` con la plantilla como
   **constante** y los datos en `args`. ⚠️ Y comprueba que la plantilla resultante **no** sea una
   cadena interpolada: el analizador `CA2254` lo señala, pero solo si está activado.
   Y, para el punto 57 (anotación `[StringSyntax]` de las plantillas), busca además — **solo para
   limpiar**, porque es aditivo:
   ```
   pragma warning disable CA2254|pragma warning restore CA2254
   NoWarn.*CA2254|dotnet_diagnostic\.CA2254
   ```
   Cada coincidencia es una supresión de `CA2254` que el consumidor escribió para poder usar estas
   llamadas. Con la anotación de la 2.3.0 **ya no es necesaria**: retírala y vuelve a compilar; si el
   aviso reaparece, es que la plantilla está **interpolada** y hay que pasarla a constante.
   ⚠️ **No** retires las supresiones de `CA1848`: ese aviso sigue siendo esperado al llamar a esta
   familia, y silenciarlo es correcto.
   Y, para el punto 58 (el sufijo `Async` de `LogCompletedResult`), busca además:
   ```
   LogCompletedResult\s*\(|LogCompletedResult<
   LogMlResultFinal
   ```
   ⚠️ Revisa **solo** las coincidencias cuyo receptor sea una expresión de tipo `Task<MlResult<T>>`
   —típicamente una llamada `*Async` **sin** `await` delante, o un `.LogCompletedResult(` encadenado
   detrás de otro `*Async`— y renómbralas a `LogCompletedResultAsync`. Las que operen sobre un
   `MlResult<T>` sincrónico **no se tocan**: esa sobrecarga conserva su nombre. El compilador te
   señala cada caso con `CS0618`, así que la vía rápida es compilar y seguir los avisos.
   Y, para el punto 59 (el `README.md` de Logging ya no desaconseja el registro estructurado), busca
   los apaños que la mejor práctica 9 de la 2.2.0 recomendaba:
   ```
   Tap\w*\s*\([^;]*_?[Ll]ogger\.Log
   \.Match\w*\s*\([^;]*_?[Ll]ogger\.Log
   ```
   Cada coincidencia cuyo **único** contenido sea la llamada al registrador es un descenso manual a
   `ILogger` que la 2.3.0 ya no necesita: puede sustituirse por la llamada equivalente de la familia
   `LogMlResult*Template`, que mantiene el raíl. ⚠️ **No** toques las que además hagan otra cosa
   (publicar un evento, actualizar una métrica, mutar estado): ahí el `Tap` sigue siendo lo
   correcto. Este barrido es **opcional**: no hay nada que rompa si no se aplica.
   Y, para el punto 60 (familia `WithLogScope` de ámbitos de registro), busca además — **solo para
   limpiar**, porque es aditivo:
   ```
   BeginScope
   using\s*\(\s*_?[Ll]ogger\.BeginScope
   ```
   Cada coincidencia es un ámbito abierto a mano. **No rompe nada** y puede quedarse como está; pero
   si el `using` envuelve una tubería de `MlResult<T>`, pasarlo a `WithLogScope` deja la tubería de
   una pieza y garantiza el cierre en un `finally`. ⚠️ **No** toques los `BeginScope` que envuelvan
   código que no sea una tubería de la librería. Y revisa si alguno de ellos envuelve un `await` de
   una `Task` **creada antes** del `using`: ese caso ya estaba mal antes y sigue estándolo, porque las
   trazas de esa tarea pueden emitirse fuera del ámbito.
   Y, para el punto 61 (la planificación se centraliza en una sola versión `2.0.0`), busca además
   — **solo si enlazabas a los documentos de planificación de este repositorio**:
   ```
   Next_Versions/2\.1/|Next_Versions/2\.1\.1/|Next_Versions/2\.[234]\.0/
   ```
   Cada coincidencia es un enlace a una carpeta que **ya no existe**. Reescríbela con la tabla de
   equivalencias de la **sección 15** de `oofp-upgrade-2.renames.md`. ⚠️ Este barrido **no** toca
   código: si no enlazas a los documentos del repositorio, no hay absolutamente nada que hacer.
   Y **no** reescribas las menciones a `2.1.1`, `2.2.0`, `2.3.0` o `2.4.0` que aparezcan en **prosa**
   o en comentarios: son narrativa histórica y siguen siendo correctas.
   Y, para el punto 43 (`MlResult._` → `MlResult.Discard`), busca además:
   ```
   MlResult\s*\.\s*_\b
   ```
   ⚠️ Busca **solo** esa forma cualificada. `_` a secas es el patrón de descarte de C# y produciría
   cientos de falsos positivos (`.Bind(_ => ...)`, `out _`): esos **no** se tocan.
   Y, para el punto 96 (retirada completa de puentes en la versión final 2.0.0), busca además:
   ```
   \[.*Obsolete(?:Attribute)?\b|\*\.Obsolete\.cs
   ```
   Inspecciona cada coincidencia y elimina solo las referencias a aliases de `MoralesLarios.OOFP`,
   usando el nombre vigente. No recrees puentes ni ficheros `*.Obsolete.cs`; conserva los atributos
   `[Obsolete]` propios del consumidor o de dependencias ajenas.
   Y, para los puntos 62 a 66 (**ciclo de vida `Scoped` único**), busca estos patrones:
   ```
   AddOofpRepositoriesTransient|AddOofpRepositoriesSingleton|AddOofpRepositoriesScoped
   Add(Transient|Scoped|Singleton)OOFPRepos
   Add(Transient|Scoped|Singleton)CrudServices(Duplex)?FpWithoutRepositories
   Add(Scopedt|Scoped|Singleton|Transient)GenServices(Duplex)?FpWithoutReposGeneral
   ```
   Toda coincidencia se sustituye por `AddOofpRepositories<T, TContext>()`,
   `AddCrudServicesFpWithoutRepositories()` o `AddCrudServicesDuplexFpWithoutRepositories()`, según
   corresponda (punto 62). Son **errores de compilación**, así que el build de la Fase 4 ya te los habrá
   señalado; este barrido sirve para encontrarlos también en **documentación, comentarios y plantillas**.
   ✅ Si la coincidencia era `AddOofpRepositoriesScoped` o `AddScopedOOFPRepos`, el cambio es **solo de
   nombre**: el ciclo de vida registrado es el mismo que antes y no hay nada más que revisar.
   ⚠️ Si la coincidencia era `AddOofpRepositoriesTransient`, `AddTransientOOFPRepos` o cualquiera de las
   variantes `Singleton`, el ciclo de vida **sí cambia** y el compilador no te lo va a avisar después de
   renombrar: comprueba si alguna clase tuya **guardaba estado** en un repositorio inyectado o dependía
   de recibir una **instancia nueva** en cada resolución. El `DbContext` sigue siendo `Scoped`, así que la
   unidad de trabajo **no** cambia.
   Para el punto 63 (`IDisposable` retirado de los repositorios), busca:
   ```
   using\s*\(\s*var\s+\w*[Rr]epo
   using\s+var\s+\w*[Rr]epo
   \w*[Rr]epo\w*\s*\.\s*Dispose\s*\(\s*\)
   override\s+void\s+Dispose
   ```
   Quita el `using`, la llamada a `Dispose()` y el `override`. Si tu repositorio derivado tiene recursos
   **propios**, implementa `IDisposable` en tu clase y libera **solo lo tuyo**: nunca el `DbContext`, que
   es propiedad del contenedor.
   Y, para el punto 64 (`IMlFileSystem` de `Singleton` a `Scoped`), busca:
   ```
   AddOOFPIO
   Assert\.Same.*IMlFileSystem|ReferenceEquals.*IMlFileSystem
   ```
   ⚠️ **Silenciosa.** Si afirmabas identidad de instancia **global** sobre `IMlFileSystem`, ahora solo se
   cumple **dentro del mismo ámbito**; si tenías un decorador **con estado** encima, regístralo tú como
   `Singleton` después de `AddOOFPIO()`.
   Y, para el punto 65 (`IMlConfigurationReader` de `Transient` a `Scoped`), busca:
   ```
   AddMlConfigurationReader
   ```
   ⚠️ **Silenciosa.** Dos resoluciones dentro del mismo ámbito devuelven ahora la **misma** instancia. La
   clase no tiene estado mutable, así que lo normal es que no haya nada que hacer; revísalo solo si la
   habías **decorado** o **heredado** añadiendo estado.
   Y, para el punto 66 (capa HTTP de `Transient` a `Scoped`), busca:
   ```
   AddMlHttp|AddRestClient|AddCompositeKeyRestClient
   ```
   ⚠️ **Silenciosa.** `IHttpApiInvoker` y los clientes REST pasan a compartirse dentro del ámbito. Si tu
   implementación de cliente REST **guarda estado mutable** entre llamadas (una caché, un *token*, un
   contador), ese estado se comparte ahora durante toda la petición: muévelo a un servicio con el ciclo
   de vida que de verdad necesite. El `HttpClient` lo sigue gestionando `IHttpClientFactory` y su ciclo
   de vida de *handlers* **no** cambia.
  Para el punto 67 (`IGetContextable` cambia de namespace), busca:
  ```
  MoralesLarios\.OOFP\.EntityFrameworkCore\.Repositories\.Imperative\.IGetContextable
  ```
  Cambia ese `using` o nombre cualificado a `MoralesLarios.OOFP.EntityFrameworkCore.Repositories.IGetContextable`.
  Para el punto 68 (familia `IThrowingEf*` retirada), busca:
  ```
  IThrowingEf(Create|Update|Delete)Repository|IThrowingEf(Read|Write|Paged|Repository)[A-Za-z]*|Repositories\.Imperative
  ```
  Migra las referencias públicas `IThrowingEfCreateRepository`, `IThrowingEfUpdateRepository` e `IThrowingEfDeleteRepository` a sus interfaces funcionales y adapta las llamadas al flujo `Try*`/`MlResult`; revisa registros y resoluciones DI. Las otras cinco interfaces eran `internal`: no las cuentes como usos del consumidor.
  Para el punto 69 (localizador de repositorios retirado), busca:
  ```
  RegisterServices\.GetRepository\s*<|ResolveRepoFp\s*<
  ```
  Sustituye la resolución estática por inyección de dependencias de la interfaz funcional requerida.
  Para el punto 70 (contexto compartido por los agregados), busca:
  ```
  Ef(Crud|Paged)Repository|Create(Reader|Writer)|ChangeTracker|ReferenceEquals
  ```
  Revisa subclases y tests que exigieran contextos, grafos de seguimiento o transacciones independientes; confirma si ahora deben compartir la unidad de trabajo del ámbito.
  Para el punto 71 (implementadores propios de `IEfRepository<T>`), busca:
  ```
  class\s+\w+\s*:\s*IEf(Repository|PagedRepository)\s*<
  ```
  Implementa `UnitOfWork` ligado al mismo `DbContext`, o sustituye la implementación propia por el agregado de la librería. Las clases derivadas de `EfCrudRepository`/`EfPagedRepository` heredan la implementación.
  Para el punto 72 (autocommit retirado), busca:
  ```
  \.Try(Add|AddRange|Update|UpdateRange|Remove|RemoveRange)(Async)?\s*\(
  ```
  Revisa las llamadas directas a repositorios: confirma con `UnitOfWork.TryCommit[Async]` o agrúpalas en `TryExecuteInTransaction[Async]`. Los usos de `ICrudServiceFp` ya confirman al completar cada escritura; no añadas un segundo commit.
   - Si aparece `PackageReference … Microsoft.AspNetCore.Mvc.Core`, **quítalo** y pon
     `<FrameworkReference Include="Microsoft.AspNetCore.App" />` (o cambia a `Microsoft.NET.Sdk.Web`).
   - Si se añaden cabeceras de paginación sobre `HttpClient`, migra a las sobrecargas de
     `HttpRequestMessage`.
   - Si hay tests o *snapshots* que fijen `Location`, `type`, URL compuestas o `TotalCount`, actualiza el
     valor esperado al comportamiento correcto de la 2.0.0.
   - **2.1.1**: sustituye los nombres en `MAYÚSCULAS` de `Constants` por sus gemelos `PascalCase`, cambia
     `Constants.DEFAULT_EX_ERROR_MESSAGE(ex)` por `EnsureFpMessages.DefaultExceptionError(ex)` y actualiza
     las aserciones que comparen literalmente los mensajes por defecto o el `ToString()` de un
     `MlResult<T>` con valor `null` (ahora `"<null>"`). Si declarabas
     `global using static MoralesLarios.OOFP.Helpers.Constants;`, sigue funcionando, pero conviene
     cualificar los usos con `Constants.` para que `CS0618` sea legible.
   - **2.1.1**: si usabas el tipo `ErrorMessage`, cámbialo por `MlError` (punto 39). Busca con límite de
     palabra y **descarta las coincidencias precedidas por un punto** (`.ErrorMessage`): esas son la
     propiedad homónima de `ValidationResult` o de `ValidationFailure` y no hay que tocarlas.
   - ⚠️ **2.1.1 (punto 40, el más delicado)**: por **cada** coincidencia del barrido de metadatos,
     verifica una a una estas cuatro cosas, porque **el compilador no avisa de ninguna**:
     1. que **ningún** mutador (`Add*`, `With*`) se llame **descartando el retorno** —esa línea pasa a
        no tener efecto—;
     2. que no se lean claves `"Ex1"` ni se discriminen excepciones con `StartsWith("Ex")` → usa
        `GetExceptions()` / `TryGetException`;
     3. que no haya un `catch (ArgumentException)` alrededor de un `Merge` esperando claves duplicadas;
     4. que no se dependa de la **identidad por referencia** de un `MlErrorDetails` (ahora `Equals` y
        `GetHashCode` son estructurales) ni del **diccionario compartido** entre instancias.
     Sustituye las claves escritas a mano por `MlErrorDetails.MetadataKeys.*` y la lectura cruda del
     diccionario por `TryGetMetadata<T>` / `MetadataView`.
   - **2.1.1**: si usabas `MlResult._`, cámbialo por `MlResult.Discard` (punto 43). Es un reemplazo
     mecánico: el valor devuelto es el mismo. **No** toques los `_` que son patrón de descarte del
     lenguaje. `MlResult.Empty()` y `MlResult.EmptyAsync()` **siguen siendo válidos** en la 2.1.1.
   - **2.2.0**: si llamabas a `LogMlResultIfFailWithExceptionAsync` sobre una `Task<MlResult<T>>`
     (punto 44), **no hay nada que cambiar en el código**, pero sí hay que revisar los tests que
     afirmaban **ausencia** de traza y los umbrales de alerta basados en recuento de errores: esa
     sobrecarga no registraba nada y ahora registra la excepción.
   - **2.2.0**: si pasabas `validBuilMessage:` o `faildMessage:` como **argumento con nombre**
     (puntos 45 y 46), renombra los dos a `validBuildMessage:` y `failBuildMessage:`. No hay puente
     posible: C# no admite alias de parámetro, pero el compilador señala cada caso con `CS1739`. **No**
     toques `failMessage`, el parámetro `string` del mensaje fijo.
   - **2.2.0**: si usabas `MyMethodFinalLog[Async]` o la clase `Extensions` de
     `MoralesLarios.OOFP.Logging` en forma estática (puntos 47 y 48), cámbialos por
     `LogActionResult[Async]` y `MlResultLogActionExtensions`. Los puentes `[Obsolete]` siguen
     funcionando en la 2.2.0, pero **desaparecen en la 3.0.0**.
   - **2.2.0**: si tus tests, tus *snapshots* o tus alertas comparaban el **texto** de los mensajes que
     construye la librería (punto 49), actualiza el valor esperado: ahora están **en inglés** y el del
     caso fallido ya no repite la palabra `Error`.
  Y, para los puntos **73 y 74** (lecturas EFCore y claves nulas), busca además:
   ```
   TryFind(?:Async)?\s*\([^;\n]*null|TryUpdate(?:Async)?\s*\([^;\n]*null|TryRemove(?:Async)?\s*\([^;\n]*null
   TryGetData(?:Async)?\s*\(|TryAll(?:Async)?\s*\(|\.AsQueryable\s*\(|IQueryable\s*<
   ```
   Para el punto 73, actualiza tests que esperaban una excepción al pasar `null` como arreglo `params`:
   ahora deben comprobar `MlResult.Fail`. Para el punto 74, revisa los usos de secuencias diferidas,
   composición y enumeración repetida; adapta los tests para comprobar el fallo al llamar al método,
   no durante un `foreach` posterior.
    Para los puntos **75 y 76**, busca además:
    ```regex
    IEfOrderedReadRepository|TryGetLastBy(?:Async)?\s*\(|Try(?:All|GetData)Pagination(?:Async)?\s*\(|HasNoKey\s*\(
    ```
    El punto 75 es aditivo: solo migra una llamada si quieres evitar materializar todas las coincidencias. Para el punto 76, comprueba los resultados de cada página y cualquier entidad `HasNoKey`; las páginas pueden cambiar y las entidades sin clave deben usar otra consulta o definir una clave EF.
    Para el punto **77**, busca `GetGenericArguments`, `GenericTypeArguments` e `IsGenericParameter`; actualiza únicamente las comparaciones de reflexión que esperen el nombre `T` en un contrato EFCore de entidad. No cambies llamadas C# ni otros parámetros genéricos llamados `T`.
    Para el punto **78**, busca `RestClientFp<`, `CompositeKeyRestClientFp<` e `ILogger<RestClientFp`/`ILogger<CompositeKeyRestClientFp`; elimina el logger de las subclases y llamadas manuales a los constructores base. Los registros `AddRestClient` no requieren cambios.
  Para el punto **79**, busca `(?:minLenght|maxLenght|lenght)\s*:` en llamadas a los puentes de longitud. Renombra solo las etiquetas de argumentos nombrados y verifica que los tres avisos de `FromStringLenght` recomiendan `CreateFromLength`; conserva los nombres de método y las llamadas posicionales.
  Para el punto **80**, busca `PageRequest|PagedResult\s*<|Validator\.TryValidateObject|RangeAttribute`; revisa validaciones y reflexiones sobre los rangos, el tamaño máximo y `TotalCount`.
  Para el punto **81**, busca `DeleteByIdAsync|PostAsync|ActionEmptyAsync` en los tests, filtros y snapshots de logs; actualiza solo las expectativas de los tres mensajes que ahora cierran el genérico con `>`.
  Para el punto **82**, busca `ValidateWithFluentValidation|BuildKeyParseErrorMessage|Problems with automatic create instance|not be extract values of pkFields`; actualiza tests, snapshots y consumidores que comparaban literalmente los mensajes.
  Para el punto **83**, busca `Try(?:Find|First|GetLast|GetLastBy)(?:Async)?\s*\(|notFoundErrorDetails\s*:\s*null`; si se pasaba `null` como detalles not-found, confirma que `TryGetErrors` devuelve `MlErrorDetails` no nulos.
  Para el punto **84**, busca `TargetFramework|net8\.0|net9\.0|net10\.0|NU1202`; confirma que todos los proyectos .NET, incluidos los que están fuera de la solución, apuntan a `net11.0`.
  Para el punto **85**, busca `using\s+(global::)?MoralesLarios\.OOFP\.ValueObjects|MoralesLarios\.OOFP\.ValueObjects` y `PackageReference\s+Include="MoralesLarios\.OOFP\.(Internals|Shared)"`; añade una referencia directa a `MoralesLarios.OOFP.ValueObjects` solo en los proyectos que usen esos tipos y hoy dependan de la transitividad de Internals/Shared.
  Para el punto **86**, busca `MapAlways(?:Async)?|(?:funcAlways|funcAlwaysAsync)\s*=\s*null|NullReferenceException`; revisa cada llamada cuyo delegado pueda ser nulo y los tests que esperaban la excepción, y actualízalos para comprobar el `MlResult` fallido.
  Para el punto **87**, busca `catch\s*\(\s*InvalidProgramException|GetValueOrThrow(?:Async)?|SecureValidValue(?:Async)?`; actualiza los catches específicos al tipo `MlResultFailureException` y usa `ErrorDetails` para inspeccionar el fallo.
  Para el punto **88**, busca `Fail(?:Async)?(?:<[^>]+>)?\s*\(|new\s+MlErrors?Details\s*\(\s*\)|ToString\(\)`; actualiza las expectativas de `Errors` vacíos y cadenas vacías, y confirma que se preservan los metadatos.
  Para el punto **89**, busca `TryGetMetadata(?:<[^>]+>)?\s*\(`; cambia a la nueva sobrecarga solo donde sea necesario distinguir `NullKey`, `KeyNotFound`, `NullValue` o `TypeMismatch`. Las llamadas actuales de dos parámetros siguen funcionando.
  Para el punto **90**, busca `IncludeResponseBodyInErrors|ReadErrorDescriptionAsync|Detalle error`; actualiza expectativas de texto/cuerpo remoto y habilita explícitamente la bandera solo si el consumidor necesita incluir respuestas HTTP fallidas.
    Para el punto **91**, busca `(?:AddHeader|AddIntHeader|AddPageNumberHeader|AddPageSizeHeader|AddPaginationHeaders)Async?\s*\(|InternalAddPagInfoAsync|DefaultRequestHeaders`; migra cada llamada de `HttpClient` a la extensión equivalente de `HttpRequestMessage` y el helper a `BuildPagedRequest`.
    Para el punto **92**, busca `RestClientFp<|CompositeKeyRestClientFp<|id-str/|GetByIdAsync|PutByIdAsync|DeleteByIdAsync|ParseKeyValues|string\.Join`; revisa las URLs construidas manualmente, las implementaciones propias de los clientes y las expectativas literales de rutas. No pre-escapes los valores al usar los clientes OOFP incluidos; para claves compuestas confirma que el servidor parte primero y decodifica después.
    Para el punto **93**, busca `TryGetDataPagination(?:Async)?\s*\(`; reordena las implementaciones de `IEfPaginator<TEntity>` y las llamadas posicionales para colocar `filter` justo después de `paginationInfo`, antes de `orderBy` y `orderByField`. Las llamadas con argumentos nombrados pueden conservar sus etiquetas.
    Para el punto **94**, busca `EnsureFp\.\w+\s*\(`; identifica validaciones síncronas solo si deseas aprovechar las nuevas variantes `Async`. No es necesario cambiar las llamadas actuales.
    Para el punto **95**, busca `\b(?:Try)?ExecSelf\w*\s*\(`, `MlResultActionsExecSelf` y `MlResultExecSelfExtensions`; cambia los métodos a `Tap*`/`TryTap*`, actualiza el contenedor estático y revisa cadenas de reflexión y `using static`. No dejes los avisos `CS0618` si el consumidor trata los avisos como errores.
  5. **Diff**:
     ```powershell
     git diff --stat
     ```
   Revisa que no haya ficheros tocados sin motivo.

---

## Fase 6 — Informe final (OBLIGATORIO)

En el apartado 5 del informe, incluye también el punto **79**: indica si había argumentos nombrados en los puentes de longitud, qué etiquetas se actualizaron y confirma que se conservaron los métodos puente, las llamadas posicionales y la alternativa `CreateFromLength` de los tres avisos. Incluye el punto **80** indicando si el consumidor validaba `PageRequest` o `PagedResult<T>` con DataAnnotations, qué expectativas cambian y si dependía de los límites `[1, 1000]` para página y tamaño. Para el punto **81**, indica si tests, filtros o snapshots comparaban literalmente los tres logs y confirma que, si existían, se actualizaron para incluir `>`. Para el punto **82**, indica si el consumidor comparaba los mensajes de creación automática del validador o de parseo de clave compuesta y confirma que se actualizaron las expectativas al nuevo texto. Para el punto **83**, indica si se pasaba explícitamente `null` como `notFoundErrorDetails` y confirma que el fallo resultante ahora conserva detalles no nulos.

Para el punto **84**, indica cuántos proyectos .NET se actualizaron, sus TFM anteriores y confirma que no quedan proyectos, referencias Microsoft, SDKs de CI o imágenes de contenedor en versiones anteriores a .NET 11; informa también si el hardware de destino y las rupturas de comportamiento .NET 11 aplican al consumidor.

Para el punto **85**, indica si el consumidor usaba `ValueObjects` solo por la transitividad de `Internals`/`Shared`; si aplica, confirma que añadió la referencia directa y que restore/build pasan. Si no lo usaba, dilo expresamente.
Para el punto **86**, indica si había llamadas con delegado nulo o tests que esperaban `NullReferenceException`; confirma que se manejan como `MlResult` fallido y que no cambió ninguna firma. Si no había esos usos, dilo expresamente.
Para el punto **87**, indica si el consumidor capturaba `InvalidProgramException` alrededor de `SecureValidValue[Async]`/`GetValueOrThrow[Async]`; confirma que usa `MlResultFailureException`, conserva el mensaje esperado y accede a `ErrorDetails` cuando necesita los errores originales. Si no había catches específicos, dilo expresamente.
Para el punto **88**, indica si se construían fallos sin errores o se esperaba `string.Empty` de `MlErrorDetails.ToString()`; confirma que se maneja el `MlError` predeterminado y que los metadatos se conservan. Si no había esas expectativas, dilo expresamente.
Para el punto **89**, indica si se adoptó el overload de tres parámetros de `TryGetMetadata` para discriminar razones; enumera las razones usadas o confirma que no fue necesario migrar llamadas existentes.
Para el punto **90**, indica si el consumidor dependía del cuerpo remoto dentro de los errores; confirma si actualizó las expectativas o habilitó `IncludeResponseBodyInErrors` explícitamente.
Para el punto **91**, indica cuántas llamadas a los diez overloads o a `InternalAddPagInfoAsync` generaban `CS0618`, qué migró a `HttpRequestMessage`/`BuildPagedRequest` y confirma que no quedan mutaciones de `DefaultRequestHeaders` dependientes de esas extensiones.
Para el punto **92**, indica si había IDs con `/`, `?`, `#`, espacios, `%`, `+`, comas, acentos o componentes vacíos; qué URLs o snapshots se actualizaron; y confirma que las claves compuestas se separan por la coma literal antes de decodificar cada componente. Distingue los clientes OOFP incluidos de cualquier implementación personalizada.
Para el punto **93**, indica cuántas implementaciones de `IEfPaginator<TEntity>` y llamadas posicionales de `TryGetDataPagination[Async]` se actualizaron; confirma el orden `paginationInfo, filter, orderBy, orderByField` y, en async, `ct` al final. Indica si las llamadas con argumentos nombrados necesitaron cambios y confirma que compilan los proyectos consumidores propios.
Para el punto **94**, indica si se adoptó alguna variante `Async`; es aditivo y no requiere cambios si no se aprovechó.
Para el punto **95**, indica cuántas llamadas `ExecSelf*`/`TryExecSelf*` y cuántos usos estáticos del contenedor se migraron; confirma que no quedan avisos `CS0618`, que las referencias de reflexión se actualizaron y que el proyecto compila con el valor real de `TreatWarningsAsErrors`.

Entrega al usuario, **en español**, un informe con:

1. **Paquetes**: tabla de antiguo → nuevo → versión instalada, por proyecto.
2. **Ficheros modificados**: número total y desglose por proyecto; incluye la tabla de todos los proyectos
  .NET con su TFM anterior y el `net11.0` final, e indica los cambios de SDK, CI y paquetes asociados.
3. **Cambios de nomenclatura aplicados**: número total y los 10 más frecuentes.
4. **Cambios semánticos revisados** (sección 3.2): qué se encontró y qué se hizo en cada caso.
5. **Cambios de comportamiento revisados** (sección 3.3): tabla con los puntos 17, 27, 28, 29, 31, 32, 34, 35,
    36, 37, 38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48 y 49, y los puntos 62, 63 y 64 del ciclo de vida, además de los puntos **73, 74, 75, 76, 77, 78, 79, 80, 81, 82 y 83** de EFCore/Http/ValueObjects y los puntos **94** (aditivo), **95** (`ExecSelf` → `Tap`) de Core y **96** (retirada completa de puentes en 2.0.0), indicando, para cada uno, si **afecta** al proyecto, qué se

    cambió y **qué debe validar el usuario** (en especial: URL emitidas, cabecera `Location`, `type` de
    `ProblemDetails`, resultados paginados y el texto de los mensajes de error por defecto). Para el
   punto **40**, enumera **explícitamente** las cuatro verificaciones silenciosas del punto 4 de la
   Fase 5 y su resultado: mutadores con el retorno descartado, claves `Ex` leídas a mano, `catch`
   muertos alrededor de `Merge` e identidad por referencia de `MlErrorDetails`. Para el punto
   **44**, indica expresamente cuántas llamadas a `LogMlResultIfFailWithExceptionAsync` sobre una
   `Task<MlResult<T>>` se han encontrado y qué tests que afirmaban ausencia de traza se han
   tenido que invertir. Para el punto **50**, indica cuántos constructores de mensaje con **efectos
   colaterales** se han encontrado y qué se ha hecho con cada uno, cuántos `Mock<ILogger>` han
   necesitado `Setup(l => l.IsEnabled(...)).Returns(true)` y cuántos tests que contaban
   invocaciones del constructor con el nivel apagado se han tenido que ajustar. Para los puntos
   **51 y 52**, basta con hacer constar que son **aditivos** y, si se han aprovechado, cuántas
   llamadas se han migrado a `EventId` y cuántas conversiones `(ILogger)` se han podido eliminar.
   Para el punto **53**, haz constar que es **aditivo** y, si se ha aprovechado, cuántos mensajes
   interpolados se han pasado a `LogMlResult*Template` y cuántos marcadores quedan escritos dentro
   de una cadena interpolada (que no publican campo y disparan `CA2254`). Para el punto **54**,
   indica cuántos registros de la **rama de fallo** se han pasado a plantilla, cuántos usan la forma
   con `Func<MlErrorDetails, object?[]>` frente a la de `params`, y cuántos literales
   `"ErrorMessage"`, `"ErrorCount"` o `"ExceptionType"` se han sustituido por las constantes de
   `MlResultLogErrorFields`. Para el punto **55**, haz constar que es **aditivo** y, si se ha
   aprovechado, cuántas parejas de llamadas (una con `EventId`, otra con el texto armado a mano) se
   han unificado en una sola llamada `LogMlResult*Template` con `EventId`, y deja escrito que el
   cruce con `ILogger<TCategory>` **sigue sin existir**, para que nadie lo busque. Para el punto
   **56**, deja constancia explícita de que la librería **no** tiene ámbitos de registro, de cuántos
   `using logger.BeginScope(...)` escritos a mano se han encontrado en el proyecto —que **no** hay que
   tocar— y de cuántas claves de correlación viajaban dentro del texto del mensaje y se han podido
   publicar como campo aprovechando el punto 53. Para el punto **57**, indica cuántas supresiones de
   `CA2254` se han podido **retirar** del proyecto y confirma que el build sigue sin emitir ese aviso;
   si queda algún `CA1848`, dilo expresamente y aclara que es **esperado** y que no hay nada que
   migrar. Para el punto **58**, indica cuántas llamadas a `LogCompletedResult` sobre una
   `Task<MlResult<T>>` se han encontrado y renombrado a `LogCompletedResultAsync`, cuántas
   coincidencias se han **descartado** por operar sobre un `MlResult<T>` sincrónico, y confirma que
   no queda ningún uso del nombre antiguo; deja escrito que la sobrecarga anterior no está disponible
       en la versión final `2.0.0`. Para el punto **59**, haz constar que es **documental** y que no
   hay nada que migrar, y, si se ha aprovechado el barrido opcional, cuántos `Tap`/`Match` cuyo
   único contenido era una llamada a `_logger.Log*` se han sustituido por la familia
   `LogMlResult*Template` y cuántos se han **descartado** por hacer algo más que registrar; deja
   escrito que los tres nombres de campo de `MlResultLogErrorFields` son **contrato** y que cualquier
   consulta o panel del destino de registro puede depender de ellos. Para el punto **60**, haz constar
   que es **aditivo** y que **deja sin efecto** lo que el punto 56 decía —los ámbitos ya existen—,
   cuántos `using (_logger.BeginScope(...))` escritos a mano se han encontrado, cuántos se han pasado a
   `WithLogScope` y cuántos se han **descartado** por no envolver una tubería de la librería; indica si
   se ha usado la sobrecarga de **plantilla** o la de **diccionario** y por qué, y deja escrito que el
   ámbito **no emite traza propia**, que se cierra siempre en un `finally`, que `WithLogScope`
   **propaga** la excepción del tramo mientras `TryWithLogScope` la convierte en fallo recuperable con
   `GetException()`, y que el ámbito asíncrono **no** cubre una tarea que ya estuviera en marcha.
   Para el punto **61**, haz constar que es **documental** y que las versiones **2.1.1**, **2.2.0**,
   **2.3.0** y **2.4.0** **nunca se publicaron**: todo lo que describen los puntos 38 a 60 forma parte
   de la **2.0.0**, y por tanto **solo hay un salto real**, `1.x → 2.0.0`. Si el proyecto enlazaba a
   `Next_Versions/2.x/`, indica cuántos enlaces se han reescrito con la sección 15 del anexo de
   renombrados; si no enlazaba a ninguno, dilo expresamente para que quede claro que no se ha omitido
   el barrido.
    Para los puntos **62** a **66** (**ciclo de vida `Scoped` único**), haz constar: cuántas
   llamadas a los **12 métodos retirados** se han encontrado y por cuál de los tres supervivientes
   (`AddOofpRepositories`, `AddCrudServicesFpWithoutRepositories`,
   `AddCrudServicesDuplexFpWithoutRepositories`) se ha sustituido cada una; deja escrito expresamente
   que quien llamaba a `AddOofpRepositories` o a `AddOofpRepositoriesScoped` **conserva el mismo
   ciclo de vida** y por tanto **no** le afecta ninguna ruptura silenciosa, y que el `DbContext`
   **sigue siendo `Scoped`** y la unidad de trabajo **no** cambia. Si el proyecto llamaba a
   `AddOofpRepositoriesTransient`, `AddTransientOOFPRepos` o a cualquiera de las variantes
   `Singleton`, indica cuántas clases se han revisado por **guardar estado** en un repositorio
   inyectado o por depender de recibir una instancia nueva en cada resolución.
   Para el punto **63**, indica cuántos `using` sobre repositorios, cuántas llamadas a `repo.Dispose()`
   y cuántos `override void Dispose()` se han retirado, y si algún repositorio derivado tenía recursos
   **propios** que hayan obligado a implementar `IDisposable` en la clase del consumidor. Para el punto
   **64**, indica si se afirmaba identidad de instancia sobre `IMlFileSystem` (`Assert.Same`,
   `ReferenceEquals`) y si existía algún **decorador con estado** registrado encima de `AddOOFPIO()`
   que haya habido que registrar explícitamente como `Singleton`. Para el punto **65**, indica si se
   resolvía `IMlConfigurationReader` esperando una instancia nueva por resolución. Para el punto
   **66**, indica si algún cliente REST derivado de `RestClientFp<…>` o `CompositeKeyRestClientFp<…>`
   **guarda estado mutable** entre llamadas, porque ese estado pasa a compartirse durante todo el
   ámbito. Si ninguno de los cinco puntos afecta
   al proyecto, **dilo expresamente** para que quede claro que no se ha omitido el barrido: las partes
   silenciosas de los puntos 64, 65 y 66 **no las señala el compilador**.
  Para el punto **67**, indica cuántos `using` o nombres cualificados de `IGetContextable` se han encontrado y cambiado al namespace `Repositories`.
  Para el punto **68**, enumera las referencias encontradas a los tres contratos públicos `IThrowingEfCreateRepository<T>`, `IThrowingEfUpdateRepository<T>` e `IThrowingEfDeleteRepository<T>`, la interfaz funcional a la que se migró cada uso y las resoluciones DI afectadas; deja constancia de que la adaptación no es un renombrado mecánico porque cambia de excepciones a `MlResult`. No cuentes las otras cinco interfaces `internal` como referencias de consumidor.
  Para el punto **69**, indica cuántas llamadas a `RegisterServices.GetRepository<TRepo>()` y `ResolveRepoFp<TRepo>()` se encontraron y cómo se sustituyó cada una por inyección de dependencias.
  Para el punto **70**, indica cuántas subclases o tests dependían de `DbContext`, `ChangeTracker` o transacciones separados, qué se cambió y confirma que el agregado y sus colaboradores comparten el contexto del ámbito.
   Para el punto **71**, indica cuántas clases consumidoras implementaban `IEfRepository<T>` o `IEfPagedRepository<T>`, cómo se implementó `UnitOfWork` ligado al contexto o qué tipos propios se sustituyeron por los agregados de la librería.
   Para el punto **72**, cuenta las llamadas directas de escritura a repositorios encontradas, cuántas ahora confirman con `UnitOfWork.TryCommit[Async]` o se agrupan con `TryExecuteInTransaction[Async]`, y valida que las rutas de `ICrudServiceFp` siguen persistiendo y que un fallo/cancelación no deja filas parciales.
6. **Resultado del build**: errores y avisos, antes y después.
7. **Resultado de los tests**: pasados/fallados, antes y después.
8. **Pendientes / intervención manual**: todo `// TODO: OOFP 2.0 — revisar`, cualquier `CS0618` que quede,
   y cualquier decisión que requiera al usuario.
9. **Siguientes pasos sugeridos**: confirmar el commit, revisar el diff, ejecutar la aplicación.

No afirmes que la migración está completa si queda **cualquier** error de compilación, test roto nuevo,
`CS0618` sin resolver o `TODO` pendiente. En ese caso, dilo explícitamente y enumera lo que falta.

---

## Recordatorios finales

- ✅ Pregunta antes de reemplazar identificadores ambiguos (`Name`, `Key`, `Value`, `Empty`, `Combine`, `Do`, `OrderBy`).
- ✅ Dos pasadas con tokens siempre que haya solapamiento entre el lado antiguo y el nuevo.
- ✅ Más largo primero, con límites de palabra.
- ✅ Compila entre tandas; no acumules 500 cambios sin verificar.
- ❌ No reformatees, no reordenes `using`, no "limpies" código.
- ❌ No toques `Program.cs`, `appsettings*.json` ni ficheros de configuración salvo que contengan nombres de la librería.
- ❌ No instales *prereleases* sin permiso.
- ❌ No des la migración por buena sin compilar.
- ⚠️ **Avisa SIEMPRE al usuario de los cambios de comportamiento de la sección 3.3**, aunque el build y los
  tests queden en verde: cambian la respuesta HTTP pública de su API y el contenido de sus listados paginados.

> 📚 Referencia completa de los 888 cambios: `Cambios Realizados/Renombrados-v2.0.0.md` en el repositorio
> de MoralesLarios.OOFP. Convenciones de nomenclatura de la 2.0.0: `CONTRIBUTING.md`.

---

## Apéndice — Versiones posteriores a la 2.0.0

Este prompt cubre el salto **1.x → 2.0.0** y, además, acumula las rupturas introducidas en cada versión
posterior. Consulta la sección 3.3 para el detalle de cada punto.

| Versión | Puntos de la 3.3 | Resumen de la ruptura |
| --- | --- | --- |
| 2.0.0 | 17, 27, 28, 29, 31, 32, 34, 35, 36, 37, 61, 62, 63, 64, 65, 66, 67, 68, 69, 70, 71, 72, 73, 74, 75, 76, 77, 78, 79, 80, 81, 82, 83, 93, 94 | Renombrado masivo de la API y correcciones de comportamiento. El punto **61** centraliza la planificación en `2.0.0`: las versiones 2.1.1, 2.2.0, 2.3.0 y 2.4.0 nunca se publicaron. Los puntos **62–66** unifican los ciclos de vida en `Scoped`; **67–70** completan el cambio de namespace y la simplificación de EFCore. El punto **71** añade `UnitOfWork` a `IEfRepository<T>`: afecta al compilador solo si el consumidor implementaba esas interfaces. El punto **72** retira el autocommit de las escrituras directas: esas llamadas ahora requieren `TryCommit[Async]` o `TryExecuteInTransaction[Async]` (**ruptura silenciosa**); `CrudServiceFp` conserva la persistencia automática. Los puntos **73–74** cambian la respuesta a claves `null` y el momento de ejecución/captura de `TryGetData`/`TryAll` síncronos; **75** añade la operación ordenada para obtener una sola fila; **76** estabiliza las páginas con clave EF y deja fallar las entidades keyless; **77** cambia a `TEntity` el nombre genérico observable por reflexión; **78** retira el parámetro `ILogger<>` de cuatro constructores públicos REST; **79** normaliza las etiquetas de argumentos nombrados de los puentes de longitud y corrige tres mensajes `[Obsolete]`; **80** corrige los rangos de DataAnnotations para paginación, de modo que validación refleja los valores que los records normalizan; **81** cierra el genérico en tres mensajes de log de `HttpApiInvoker`; **82** mejora los textos de fallo al instanciar validadores y al interpretar claves compuestas; **83** evita resultados fallidos con `FailureDetails = null` si se pasa `null` a los overloads read not-found; **93** reordena los parámetros públicos de paginación EFCore: las implementaciones de `IEfPaginator<TEntity>` y las llamadas posicionales deben mover `filter` al segundo argumento.
| 2.0.0 (TFM) | 84 | Los paquetes requieren `net11.0`; actualiza todos los proyectos del consumidor, sus dependencias Microsoft y el SDK. |
| 2.0.0 (Shared) | 85 | `Shared` deja de traer `ValueObjects` transitivamente; declara el paquete directamente si usas sus tipos. |
| 2.0.0 (Core) | 86 | `MapAlways` transforma un delegado nulo de `NullReferenceException` a un `MlResult` fallido. |
| 2.0.0 (Core) | 87 | `GetValueOrThrow` pasa de `InvalidProgramException` a `MlResultFailureException`, que expone `ErrorDetails`. |
| 2.0.0 (Core) | 88 | `Fail` añade un error predeterminado cuando no hay errores y `MlErrorDetails.ToString()` deja de devolver vacío. |
| 2.0.0 (Core) | 89 | Nuevo overload aditivo de `TryGetMetadata` que diferencia clave nula/ausente, valor nulo y tipo incorrecto. |
| 2.0.0 (Http) | 90 | `ReadErrorDescriptionAsync` deja de incluir el cuerpo remoto por defecto; activa `IncludeResponseBodyInErrors` si es necesario. |
| 2.0.0 (Http) | 91 | Retira los overloads y `InternalAddPagInfoAsync` sobre `HttpClient`; migra a `HttpRequestMessage`/`BuildPagedRequest`. |
| 2.0.0 (Http/Controllers) | 92 | Los clientes codifican IDs por segmento; las claves compuestas usan `MlCompositeKey.Separator`, se parten antes de decodificar cada componente y cambian las URLs con caracteres reservados. |
| 2.0.0 (Core) | 94 | Adición de 172 variantes `Async` para validaciones `EnsureFp`; las tareas completadas delegan en las validaciones síncronas y no requieren migración. |
| 2.0.0 (Core) | 95 | Renombra `ExecSelf*`/`TryExecSelf*` a `Tap*`/`TryTap*`; los nombres y el contenedor intermedio anteriores se retiraron sin puente. |
| 2.0.0 (Compatibilidad) | 96 | Retira todos los puentes `[Obsolete]`, ficheros `*.Obsolete.cs` y aliases; migra las referencias antiguas antes de compilar. |
| 2.1.1 | 38, 39, 40, 41, 42, 43 | Normalización de `Constants`, mensajes corregidos, `EnsureFpMessages` público, `ErrorMessage` retirado, **saneamiento del contenedor de metadatos de `MlErrorDetails`**, `TryGetValue` / `TryGetErrors` (aditivo) y **troceado de la clase `Extensions`**, además de la retirada de `MlResult._` en favor de `Discard` |
| 2.3.0 | 53, 54, 55, 56, 57, 58, 59 | **242 firmas nuevas aditivas** y la **anotación `[StringSyntax]` de los 241 parámetros de plantilla** (punto 57, con `CA2254 = 0` medido en una sonda con analizadores estrictos): la familia `LogMlResult*Template`, que acepta una **plantilla de mensaje** y sus argumentos y los entrega a `ILogger.Log` **sin interpolar**, de modo que los marcadores viajan como **campos estructurados** en lugar de diluirse en la cadena (35 firmas), y su extensión a la **rama de fallo** en las cuatro familias `IfFail*` (172 firmas), con el tipo nuevo `MlResultLogErrorFields`, que **fija como contrato** los nombres de campo `ErrorMessage`, `ErrorCount` y `ExceptionType`. ✅ **Sin rupturas**: el sufijo `Template` deja el conjunto de nombres disjunto del anterior y no se ha modificado ninguna firma previa. Además, el **cruce del eje `EventId` con la plantilla** (35 firmas), que deja sin efecto la nota de la 2.2.0 según la cual los ejes no se combinaban: ahora `EventId` × plantilla **sí**, `ILogger<TCategory>` **no**. ⚠️ Y **una sola ruptura**, el punto 58: la sobrecarga `async` de `LogCompletedResult` que recibe una `Task<MlResult<T>>` recupera el sufijo `Async` que la épica 4 de la 2.2.0 le dejó a medias, con puente `[Obsolete]` hasta la 3.0.0 (`CS0618`). Y, para cerrar la versión, el punto 59: el `README.md` de `MoralesLarios.OOFP.Logging` **retira las seis afirmaciones** que decían que no había registro estructurado y documenta el raíl de plantillas de extremo a extremo; es documental, no hay nada que migrar, pero **invalida la mejor práctica 9 de la 2.2.0**, que mandaba bajarse a `ILogger` en un `ExecSelf`/`Match` para publicar campos |
| 2.2.0 | 44, 45, 46, 47, 48, 49, 50, 51, 52 | Corrección de la **llamada cruzada** de `LogMlResultIfFailWithExceptionAsync` sobre `Task<MlResult<T>>` (esa sobrecarga **no registraba nada**), **normalización de la nomenclatura pública** de `MoralesLarios.OOFP.Logging` (`validBuilMessage` → `validBuildMessage`, `faildMessage` → `failBuildMessage`, `MyMethodFinalLog[Async]` → `LogActionResult[Async]`, clase `Extensions` → `MlResultLogActionExtensions`) y **unificación en inglés** del idioma de los mensajes que emite la librería. Además, **evaluación perezosa** del constructor de mensaje (`IsEnabled` antes de construir) y **56 firmas nuevas aditivas**: 35 con `EventId` y 21 con `ILogger<TCategory>`. ⚠️ **Tres rupturas silenciosas (44, 49 y 50)** |
| 2.4.0 | 60 | **16 firmas nuevas aditivas**: la familia **`WithLogScope`** de **ámbitos de registro**, que responde a lo que el punto 56 había dejado abierto a propósito. El recuento de `BeginScope` en producción pasa de **`0`** a **`8`**. Son cuatro ficheros `partial`: `WithLogScope` sincrónico (2 firmas), `WithLogScopeAsync` (6), `TryWithLogScope` (2) y `TryWithLogScopeAsync` (6). El ámbito envuelve un **tramo recibido como función**, admite las propiedades como **plantilla + argumentos** —anotada con `[StringSyntax]`, igual que el punto 57— o como **diccionario** entregado tal cual a `BeginScope`, **no emite traza propia** y se cierra siempre en un `finally`. `WithLogScope` **propaga** la excepción del tramo; `TryWithLogScope` la convierte en un `MlResult<T>` fallido con la excepción en los metadatos, recuperable con `GetException()`. ✅ **Sin rupturas**: ningún nombre anterior cambia y ninguna firma previa se modifica. ⚠️ Dos límites conocidos: el ámbito asíncrono **no** cubre una tarea que ya estuviera en marcha antes de abrirlo —hay que arrancarla desde el tramo— y el **cruce** del ámbito con `EventId`, con los seis niveles o con `ILogger<TCategory>` **no existe**; el identificador de correlación generado por la librería queda aplazado a la 3.0.0 |

> ⚠️ **Las versiones 2.1.1, 2.2.0, 2.3.0 y 2.4.0 de esta tabla nunca se publicaron como paquete.** Se
> usaron como **etiquetas de planificación** internas mientras se trabajaba, y las filas se conservan
> porque los puntos de la sección 3.3 las citan por su número. A efectos prácticos: **todo** lo que
> describen los puntos **38 a 60** está **dentro de la 2.0.0**, los **17** paquetes del repositorio
> declaran `2.0.0`, y por tanto **el único salto que existe es `1.x → 2.0.0`**. Las tres notas de salto
> que siguen se conservan por trazabilidad histórica: si vienes de una 1.x, aplica este prompt de
> principio a fin y no tienes que elegir ningún subconjunto de puntos. Ver el punto **61**.
>
> 🧭 Si vienes de una 2.0.x y solo quieres subir a la 2.1.1, **sáltate las fases 1 a 3** (los namespaces y la
> nomenclatura no cambian) y aplica únicamente los puntos **38, 39, 40, 41, 42, 43, 44, 45, 46, 47, 48, 49, 50, 51, 52, 53, 54, 55, 56, 57, 58, 59 y 60** de la sección 3.3 más el barrido
> específico del punto 4 de la Fase 5.
>
> 🧭 El salto **2.2.0 → 2.3.0** exige **una sola cosa**: atender el punto **58**, el renombrado de la
> sobrecarga `async` de `LogCompletedResult`, que el compilador te señala con `CS0618` y se resuelve
> añadiendo el sufijo `Async` a la llamada. Los otros cinco puntos, el **53**, el **54**, el **55**, el
> **56** y el **57**, son aditivos. Léelos solo si quieres aprovechar el registro estructurado; el
> **54** interesa especialmente si montas alertas sobre la rama de fallo, porque fija los nombres de
> campo como contrato, y el **55** si ya filtrabas por `EventId` y habías tenido que renunciar a los
> campos. El **56** no pide ninguna acción: solo deja escrito que los **ámbitos de registro** siguen
> a cero a propósito y cómo correlacionar trazas mientras tanto. Y el **57** solo te interesa si
> tienes analizadores estrictos: puedes **retirar** las supresiones de `CA2254` que hubieras escrito
> alrededor de estas llamadas, aunque los avisos `CA1848` seguirán ahí y son esperados.
>
> 🧭 El salto **2.3.0 → 2.4.0** **no exige nada**: el único punto de la versión, el **60**, es
> aditivo. Léelo si quieres dejar de abrir ámbitos a mano, si necesitas agrupar las trazas de **una
> ejecución concreta** —que es lo que el `EventId` no hace— o si quieres que una excepción del tramo
> envuelto no propague. Lo que sí conviene hacer es un barrido de `BeginScope` en el proyecto: lo que
> encuentres seguirá funcionando, pero probablemente quepa dentro de un `WithLogScope`.
>
> ⚠️ Aun así, **no te saltes el punto 40**: es el único de la 2.1.1 cuyos cambios son en su mayoría
> invisibles para el compilador. Un salto 2.0.x → 2.1.1 que compile a la primera y pase los tests puede
> seguir teniendo líneas que han dejado de tener efecto (mutadores con el retorno descartado).
