# MoralesLarios.OOFP.Application — Servicios CRUD genéricos con DTOs y ProblemDetails

Capa de aplicación que se sitúa entre los repositorios de [`MoralesLarios.OOFP.EntityFrameworkCore`](../MoralesLarios.OOFP.EntityFrameworkCore/README.md) y los controladores web. Aporta tres cosas en un solo tipo genérico: **CRUD completo**, **mapeo automático entidad ⇄ DTO** con [Mapster](https://github.com/MapsterMapper/Mapster) y **trazado del inicio y del final** de cada operación, todo sobre el raíl de [`MlResult<T>`](../../docs/reference/core/core-types/MlResult.md).

Incluye además `MlProblemDetails`, una fábrica de errores con la forma de **RFC 7807 (`ProblemDetails`)** para que la capa HTTP los convierta en respuestas sin trabajo adicional.

---

## Índice

1. [¿Qué problema resuelve?](#qué-problema-resuelve)
2. [Instalación y dependencias](#instalación-y-dependencias)
3. [Estructura del proyecto](#estructura-del-proyecto)
4. [Los dos modos: simple y duplex](#los-dos-modos-simple-y-duplex)
5. [Anatomía de una operación](#anatomía-de-una-operación)
6. [`ICrudServiceFp<TEntity, TDto>` — modo simple](#icrudservicefptentity-tdto--modo-simple)
7. [`ICrudServiceFp<TEntity, TRequest, TResponse>` — modo duplex](#icrudservicefptentity-trequest-tresponse--modo-duplex)
8. [Los parámetros de mensajes](#los-parámetros-de-mensajes)
9. [Las parejas `Async` / `ProblemDetailsAsync`](#las-parejas-async--problemdetailsasync)
10. [`MlProblemDetails` — errores RFC 7807](#mlproblemdetails--errores-rfc-7807)
11. [Registro en el contenedor](#registro-en-el-contenedor)
12. [Mapeo con Mapster](#mapeo-con-mapster)
13. [⚠️ Particularidades reales del código fuente](#️-particularidades-reales-del-código-fuente)
14. [⚠️ Lo que NO incluye](#️-lo-que-no-incluye)
15. [Ejemplos prácticos](#ejemplos-prácticos)
16. [Tabla de decisión rápida](#tabla-de-decisión-rápida)
17. [Mejores prácticas](#mejores-prácticas)
18. [Resumen](#resumen)
19. [Ver también](#ver-también)

---

## ¿Qué problema resuelve?

En una API típica, el servicio de aplicación de cada entidad repite el mismo guion: traza la entrada, valida, mapea el DTO a la entidad, llama al repositorio, mapea el resultado de vuelta y traza el desenlace. Multiplicado por cinco operaciones y por cada entidad.

❌ **Escrito a mano para cada entidad:**

```csharp
public async Task<VinoDto> CreateAsync(VinoDto dto, CancellationToken ct)
{
    _logger.LogInformation("Creando vino…");

    if (dto is null) throw new ArgumentNullException(nameof(dto));

    var entidad = _mapper.Map<Vino>(dto);

    try
    {
        var creada = await _repo.AddAsync(entidad, ct);
        _logger.LogInformation("Vino {Id} creado", creada.Id);
        return _mapper.Map<VinoDto>(creada);
    }
    catch (Exception ex)
    {
        _logger.LogError(ex, "Error al crear el vino");
        throw;
    }
}
// …y lo mismo para All, FindById, Update y Delete. Por cada entidad.
```

✅ **Con `CrudServiceFp<TEntity, TDto>`:**

```csharp
// No escribes nada: el servicio genérico ya lo hace
services.AddCrudServicesFpWithoutRepositories();

// Y lo usas directamente
public class VinosController(ICrudServiceFp<Vino, VinoDto> _service)
{
    public Task<MlResult<VinoDto>> Crear(VinoDto dto, CancellationToken ct)
        => _service.CreateAsync(dto, ct);
}
```

| Problema | Cómo lo resuelve |
|---|---|
| CRUD repetido por entidad | Un único servicio genérico registrado con tipos abiertos |
| Mapeo manual entidad ⇄ DTO | `Adapt<T>()` de Mapster por convención |
| Trazas dispersas | Log automático al inicio y al final de cada operación |
| Excepciones para el "no encontrado" | `MlErrorDetails` con estructura `ProblemDetails` |
| DTO de entrada ≠ DTO de salida | El modo **duplex** de tres parámetros genéricos |

---

## Instalación y dependencias

| Dependencia | Versión | Para qué |
|---|---|---|
| `Mapster` | 7.4.0 | 🔑 `Adapt<T>()`, el mapeo entidad ⇄ DTO |
| `Microsoft.Extensions.Configuration.Abstractions` | 11.0.0 | ⚠️ Declarada pero **no se usa** |
| [`MoralesLarios.OOFP.EntityFrameworkCore`](../MoralesLarios.OOFP.EntityFrameworkCore/README.md) | — | 🔑 `IEfRepository<TEntity>`, `ParseKeyValues` |
| [`MoralesLarios.OOFP.Logging`](../MoralesLarios.OOFP.Logging/README.md) | — | 🔑 `LogMlResultInformationAsync`, `LogCompletedResultAsync` |
| [`MoralesLarios.OOFP.Shared`](../MoralesLarios.OOFP.Shared/README.md) | — | Tipos internos compartidos |

Destino: **`net11.0`**. Versión del paquete: **2.0.0**.

> ⚠️ **Arrastra `EntityFrameworkCore` como dependencia obligatoria.** El servicio depende de `IEfRepository<TEntity>` en el constructor, así que **no puedes usar esta capa con otro tipo de persistencia** (Dapper, MongoDB, un servicio remoto…) sin implementar tú `IEfRepository<T>`.

```csharp
using MoralesLarios.OOFP.Application;             // MlProblemDetails, RegisterServices
using MoralesLarios.OOFP.Application.Services;    // ICrudServiceFp<,>, CrudServiceFp<,>
```

---

## Estructura del proyecto

```
MoralesLarios.OOFP.Application/
├── Services/
│   ├── ICrudServiceFp.cs         → los dos contratos: <TEntity,TDto> y <TEntity,TRequest,TResponse>
│   ├── CrudServiceFp.cs          → las dos implementaciones (todos los métodos virtual)
│   └── GenService.cs            → ⚠️ FICHERO VACÍO
├── Helpers/
│   ├── Extensions.cs            → BuildEntityNotFoundError
│   └── Constants.cs             → Name ProblemsDetails => "ProblemsDetails"
├── MlProblemDetails.cs         → 15 fábricas de errores RFC 7807
├── RegisterServices.cs          → 6 extensiones de registro
└── GlobalUsings.cs
```

> ⚠️ **`Services/GenService.cs` está completamente vacío** (0 bytes). Aparece en el proyecto pero no aporta nada: **no existe ninguna variante OOP** del servicio, a diferencia de lo que ocurre en `EntityFrameworkCore`.

---

## Los dos modos: simple y duplex

| Modo | Interfaz | Entrada | Salida | Cuándo |
|---|---|---|---|---|
| **Simple** | `ICrudServiceFp<TEntity, TDto>` | `TDto` | `TDto` | El mismo DTO sirve para leer y escribir |
| **Duplex** | `ICrudServiceFp<TEntity, TRequest, TResponse>` | `TRequest` | `TResponse` | El DTO de entrada difiere del de salida |

```csharp
// Simple: VinoDto entra y sale
ICrudServiceFp<Vino, VinoDto> servicioSimple;

// Duplex: entra VinoRequest (sin Id), sale VinoResponse (con Id y campos calculados)
ICrudServiceFp<Vino, VinoRequest, VinoResponse> servicioDuplex;
```

> 💡 **Usa el modo duplex en APIs públicas**: el DTO de entrada no debería exponer `Id`, campos de auditoría ni claves ajenas internas, mientras que el de salida sí necesita el `Id` generado.

Ambos modos tienen **exactamente los mismos 11 métodos**; solo cambian los tipos.

---

## Anatomía de una operación

Todas las operaciones siguen la misma estructura de cinco pasos. Este es `CreateAsync` completo:

```csharp
public virtual Task<MlResult<TDto>> CreateAsync(TDto dto, CancellationToken ct = default!, …)
{
    var result = _logger.LogMlResultInformationAsync(                    // 1️⃣ traza de entrada
                             initialMessage ?? $"Creating a new record …")
                        .BindAsync  ( _     => EnsureFp.NotNull(dto, …)) // 2️⃣ validación
                        .TryMapAsync( _     => dto.Adapt<TEntity>())     // 3️⃣ DTO → entidad
                        .BindAsync  (bdData => _repo.TryAddAsync(bdData, token: ct))  // 4️⃣ persistencia
                        .MapAsync   (bdData => bdData.Adapt<TDto>())     // 5️⃣ entidad → DTO
                        .LogCompletedResultAsync(logger: _logger,          // 6️⃣ traza de salida
                                               validBuildMessage: …,
                                               failBuildMessage : …);
    return result;
}
```

**El detalle más curioso**: la cadena **arranca desde el propio logger**.

```csharp
_logger.LogMlResultInformationAsync(mensaje)   // devuelve Task<MlResult<ILogger>>
```

Es decir, el primer eslabón del raíl es un `MlResult<ILogger>` que envuelve al propio logger. Los `BindAsync` posteriores descartan ese valor con `_ =>` y el raíl continúa con los tipos reales.

> 💡 **Consecuencia práctica**: la traza de entrada se emite **siempre**, incluso si la validación posterior falla. Es intencionado: sabes que la operación se intentó.

> 💡 **Todos los métodos son `virtual`**: puedes heredar de `CrudServiceFp<Vino, VinoDto>` y sobrescribir solo `CreateAsync` para añadir una regla de negocio, dejando el resto tal cual.

---

## `ICrudServiceFp<TEntity, TDto>` — modo simple

```csharp
public interface ICrudServiceFp<TEntity, TDto>
    where TEntity : class
    where TDto    : class
{
    // Consulta de todos
    Task<MlResult<IEnumerable<TDto>>> AllAsync(CancellationToken ct = default!,
                                               string initialMessage = null!,
                                               Func<IEnumerable<TDto>, string> successMessageFactory = null!,
                                               Func<MlErrorDetails, string>   failMessageBuilder  = null!);

    // Búsqueda por clave
    Task<MlResult<TDto?>> FindByIdAsync                (…, params object[] keyValues);
    Task<MlResult<TDto?>> FindByIdProblemsDetailsAsync (MlErrorDetails notFoundErrorDetails, …, params object[] keyValues);

    // Creación
    Task<MlResult<TDto>>  CreateAsync(TDto dto, …);

    // Modificación: con y sin comprobación de existencia
    Task<MlResult<TDto>>  UpdateAsync              (TDto dto, …, params object[] keyValues);
    Task<MlResult<TDto>>  UpdateAsync              (TDto dto, …);                       // sin pk
    Task<MlResult<TDto>>  UpdateAsync(TDto dto, MlErrorDetails notFoundErrorDetails, …, params object[] keyValues);

    // Borrado: por clave o por entidad
    Task<MlResult<TDto>>  DeleteAsync              (…, params object[] keyValues);
    Task<MlResult<TDto>>  DeleteAsync              (TDto dto, …);
    Task<MlResult<TDto>>  DeleteProblemDetailsAsync(MlErrorDetails notFoundErrorDetails, …, params object[] keyValues);
}
```

| Método | Qué hace | Comprueba existencia |
|---|---|---|
| `GetPagedAsync` | `TryAllAsync` → `Adapt<IEnumerable<TDto>>` | — |
| `FindByIdAsync` | `TryFindAsync` por PK | ✅ (mensaje por defecto) |
| `FindByIdProblemsDetailsAsync` | Igual, con tu `MlErrorDetails` | ✅ (tu mensaje) |
| `CreateAsync` | Valida, mapea e inserta | — |
| `UpdateAsync(dto, …, pk)` | `TryFind` + `TryUpdate` | ✅ |
| `UpdateAsync(dto, …)` | `TryUpdate` directo | ❌ |
| `DeleteAsync(…, pk)` | `TryFind` + `TryRemove` | ✅ |
| `DeleteAsync(dto, …)` | Mapea y borra directamente | ❌ |

> 💡 **`FindByIdAsync` devuelve `MlResult<TDto?>`** (con `?`). Sin embargo, si la fila no existe el repositorio ya devuelve `Fail`, así que en la práctica **un `Valid` nunca trae `null`**. La anulabilidad es defensiva.

---

## `ICrudServiceFp<TEntity, TRequest, TResponse>` — modo duplex

Mismos 11 métodos, con `TRequest` en la entrada y `TResponse` en la salida:

```csharp
Task<MlResult<IEnumerable<TResponse>>> AllAsync(…);
Task<MlResult<TResponse?>>             FindByIdAsync(…, params object[] keyValues);
Task<MlResult<TResponse>>              CreateAsync(TRequest dtoRequest, …);
Task<MlResult<TResponse>>              UpdateAsync(TRequest dtoRequest, …, params object[] keyValues);
Task<MlResult<TResponse>>              DeleteAsync(TRequest dtoRequest, …);
// …
```

El flujo mapea **dos veces con tipos distintos**:

```csharp
.TryMapAsync( _     => dtoRequest.Adapt<TEntity>())    // TRequest → TEntity
.BindAsync  (bdData => _repo.TryAddAsync(bdData, ct))
.MapAsync   (bdData => bdData.Adapt<TResponse>())      // TEntity  → TResponse
```

> 💡 **Los mensajes del modo duplex son más descriptivos**: usan la propiedad privada `DtosDescType`, que genera `"dto Request VinoRequest to dto Response VinoResponse"`.

---

## Los parámetros de mensajes

Cada operación acepta **tres parámetros opcionales** para controlar el trazado:

| Parámetro | Tipo | Cuándo se usa |
|---|---|---|
| `initialMessage` | `string` | Traza de entrada. Si es `null`, mensaje por defecto en inglés |
| `successMessageFactory` | `Func<TDto, string>` | Traza de éxito, recibe el resultado |
| `failMessageBuilder` | `Func<MlErrorDetails, string>` | Traza de error, recibe los errores |

```csharp
await _service.CreateAsync(
          dto,
          ct,
          initialMessage     : $"Alta de vino solicitada por {usuario}",
          successMessageFactory: v => $"Vino creado con Id {v.Id}",
          failMessageBuilder : e => $"No se pudo crear el vino: {e.GetErrorsSummary()}");
```

Si no los pasas, los mensajes por defecto son genéricos y **en inglés**:

```
"Creating a new record in the table corresponding to dto VinoDto"
"The record was created successfully in the table corresponding to dto VinoDto"
"An error occurred while creating a new record in the table corresponding to dto VinoDto. Error: …"
```

> ⚠️ **`DeleteAsync` no acepta `successMessageFactory`.** Solo `initialMessage` y `failMessageBuilder`: el mensaje de éxito del borrado **está fijado en el código** y no se puede personalizar. Es una asimetría respecto al resto de operaciones.

> 💡 **Los mensajes por defecto exponen el nombre del tipo DTO.** Van al log, no a la respuesta HTTP, así que no hay fuga de información al cliente; pero si el log es accesible, tenlo en cuenta.

---

## Las parejas `Async` / `ProblemDetailsAsync`

Tres operaciones vienen duplicadas, y la diferencia es **quién construye el error de "no encontrado"**:

```csharp
// Versión corta: el mensaje lo genera la librería
public virtual Task<MlResult<TDto?>> FindByIdAsync(…, params object[] keyValues)
    => FindByIdProblemsDetailsAsync(
           notFoundErrorDetails: typeof(TDto).Name.BuildEntityNotFoundError(pk),   // 🔑 automático
           …);
```

Y el helper que lo genera:

```csharp
public static MlErrorDetails BuildEntityNotFoundError(this string tableName, params object[] keyValues)
    => MlErrorDetails.FromErrorMessageDetails(
           $"No data found for the {tableName} table by Id ({pk.ParseKeyValues()})",
           new Dictionary<string, object> { ["NotFound"] = $"No data found for the {tableName} table by Id ({pk.ParseKeyValues()})" });
```

| Pareja | Usa |
|---|---|
| `FindByIdAsync` / `FindByIdProblemsDetailsAsync` | Búsqueda |
| `UpdateAsync(…, pk)` / `UpdateAsync` | Modificación |
| `DeleteAsync(…, pk)` / `DeleteProblemDetailsAsync` | Borrado |

> ✅ **Usa las variantes `ProblemDetailsAsync` con `MlProblemDetails.NotFoundError(…)`** cuando el error vaya a convertirse en respuesta HTTP: así obtienes el `Status = 404` y la estructura RFC 7807 completa, mientras que la versión corta solo produce una clave `"NotFound"` sin código de estado.

> ⚠️ **El nombre es engañoso**: `FindByIdProblemsDetailsAsync` no *genera* un `ProblemDetails`, solo **acepta** el `MlErrorDetails` que le pases. Y la versión corta **tampoco** produce un `ProblemDetails` con `Status`: el diccionario que crea `BuildEntityNotFoundError` usa la clave `"NotFound"`, no `"ProblemsDetails"`, así que **la capa HTTP no la reconocerá como 404**.

---

## `MlProblemDetails` — errores RFC 7807

Clase estática con **15 fábricas** que devuelven un `MlErrorDetails` cuyo diccionario de detalles contiene la clave `"ProblemsDetails"` con la forma estándar.

```csharp
public static MlErrorDetails NotFoundError(string title = null!, string detail = null!,
                                            string type = null!, Dictionary<string, object> errors = null!)
    => (title ?? "Not found",
        new Dictionary<string, object>
        {
            { "ProblemsDetails", new
                {
                      Status     = 404,
                      Title      = title  ?? "Not found",
                      Detail     = detail ?? "The requested resource was not found.",
                      Type       = type   ?? "https://www.puntonetalpunto.net/",
                      Errors     = errors ?? new Dictionary<string, object>(),
                      StatusCode = 404
                }
            }
        });
```

| Fábrica | Status | Título por defecto |
|---|---|---|
| `CreateProblemDetails(statusCode, …)` | *el que pases* | `"Error Details"` |
| `BadRequestError` | 400 | `"Bad request"` |
| `UnauthorizedError` | 401 | `"Unauthorized"` |
| `ForbiddenError` | 403 | `"Forbidden"` |
| `NotFoundError` | 404 | `"Not found"` |
| `MethodNotAllowedError` | 405 | `"Method not allowed"` |
| `ConflictError` | 409 | `"Conflict"` |
| `UnprocessableContentError` | 422 | `"Unprocessable content"` |
| `TooManyRequestsError` | 429 | `"Too many requests"` |
| `InternalServerError` | 500 | `"Internal server error"` |
| `NotImplementedError` | 501 | `"Not implemented"` |
| `BadGatewayError` | 502 | `"Bad gateway"` |
| `ServiceUnavailableError` | 503 | `"Service unavailable"` |
| `GatewayTimeoutError` | 504 | `"Gateway timeout"` |

### La sobrecarga para validación de DataAnnotations

`BadRequestError` tiene una segunda forma que agrupa `ValidationResult` por miembro:

```csharp
public static MlErrorDetails BadRequestError(string title, string detail, string type,
                                              IEnumerable<ValidationResult> validationResults)
{
    var errors = validationResults?
                    .GroupBy    (x => string.Join(", ", x.MemberNames))
                    .ToDictionary(g => string.IsNullOrEmpty(g.Key) ? "validation" : g.Key,
                                  g => (object)g.Select(v => v.ErrorMessage).ToList())
                 ?? new Dictionary<string, object>();

    return BadRequestError(title, detail, type, errors);
}
```

> 💡 **Encaja directamente con [`Validation.Dataannotations`](../MoralesLarios.OOFP.Validation.DataAnnotations/README.md)**, que produce `IEnumerable<ValidationResult>`. El resultado es un `errors` con la forma `{ "Nombre": ["El nombre es obligatorio"] }`, idéntica a la de `ModelState` de ASP.NET Core.

> ⚠️ **`Status` y `StatusCode` están duplicados** en cada objeto con el mismo valor. Redundante, pero inofensivo.

> ⚠️ **La URL `type` por defecto es `https://www.puntonetalpunto.net/`**, el sitio del autor. Según RFC 7807, `type` debería ser un URI que identifique **el tipo de problema**. **Pasa siempre tu propio `type`** en APIs públicas.

> ⚠️ **El objeto interno es anónimo**, no un `ProblemDetails` de ASP.NET Core. La capa que lo consuma debe leerlo por reflexión o serializarlo tal cual.

---

## Registro en el contenedor

**Dos extensiones, un modo cada una, y un único ciclo de vida: `Scoped`.**

```csharp
// Modo simple: ICrudServiceFp<,>
services.AddCrudServicesFpWithoutRepositories();

// Modo duplex: ICrudServiceFp<,,>
services.AddCrudServicesDuplexFpWithoutRepositories();
```

Cada una registra el tipo genérico **abierto**, así que sirve para cualquier combinación de entidad y DTO sin registrar nada más:

```csharp
services.AddScoped(typeof(ICrudServiceFp<,>), typeof(CrudServiceFp<,>));
```

> ✅ **`Scoped` es el único ciclo de vida admitido en la librería.** El servicio no guarda estado propio: solo compone el repositorio y el `ILogger` que recibe por constructor. Y ese repositorio vive *al lado* del `DbContext`, que es `Scoped`: registrar el servicio con el mismo ciclo de vida hace que servicio, repositorio y contexto compartan ámbito y unidad de trabajo, y elimina de raíz la *captive dependency* que provocaban las variantes `Singleton` de la 1.x.

> ✅ **Simplificado en 2.0.0:** la 1.x tenía **seis** métodos (`Add{Transient|Scoped|Singleton}CrudServices[Duplex]FpWithoutRepositories`, y antes aún `AddScopedtGenServicesFpWithoutReposGeneral` con la errata `Scopedt`). Ahora son **dos**, sin prefijo de ciclo de vida, porque solo hay uno.

> ⚠️ Solo existen estas dos sobrecargas: **no hay una variante "con repositorios"** (los
> repositorios se registran aparte).

### Configuración completa mínima

```csharp
builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cs));

// 1️⃣ Los repositorios, por entidad
builder.Services.AddOofpRepositories<Vino, AppDbContext>();

// 2️⃣ El servicio genérico, una sola vez
builder.Services.AddCrudServicesFpWithoutRepositories();
```

> 🔑 **El registro de repositorios es por entidad; el del servicio, una sola vez.** El servicio genérico resuelve `IEfRepository<TEntity>` por constructor, así que si olvidas el `AddOofpRepositories<TEntity, TContext>()` la inyección del servicio fallará al resolverse.

> ✅ **No hay que elegir ciclo de vida**: tanto el servicio como los repositorios se registran como `Scoped`, igual que en [`EntityFrameworkCore`](../MoralesLarios.OOFP.EntityFrameworkCore/README.md) y que el propio `DbContext`.

---

## Mapeo con Mapster

El mapeo se hace con `Adapt<T>()`, que **no requiere configuración** si los nombres de propiedad coinciden:

```csharp
dto.Adapt<TEntity>()      // DTO  → entidad
bdData.Adapt<TDto>()      // entidad → DTO
```

Si los nombres difieren, configura Mapster **una vez** al arrancar:

```csharp
TypeAdapterConfig<Vino, VinoDto>.NewConfig()
    .Map(dest => dest.NombreCompleto, src => $"{src.Nombre} ({src.Bodega})")
    .Ignore(dest => dest.CampoCalculado);
```

> ⚠️ **El mapeo va dentro de `TryMapAsync`**, así que un error de configuración de Mapster **no lanza: se convierte en `Fail`**. Es seguro, pero el error puede pasar desapercibido si no revisas el log. Valida tus mapeos con `TypeAdapterConfig.Global.Compile()` al arrancar.

> ⚠️ **`DeleteAsync(dto, …)` usa `MapAsync`, no `TryMapAsync`** para el mapeo:
> ```csharp
> .MapAsync( _ => dto.Adapt<TEntity>())    // ⚠️ Map, no TryMap
> ```
> Es la **única** operación con esta inconsistencia. Si el mapeo lanza, **la excepción se propaga** en lugar de convertirse en `Fail`.

---

## ⚠️ Particularidades reales del código fuente

### 1. ❗ `UpdateAsync` descarta la entidad recuperada

```csharp
.BindAsync  ( _     => _repo.TryFindAsync(notFoundErrorDetails, ct, pk))  // 1️⃣ busca…
.TryMapAsync( _     => dto.Adapt<TEntity>())                              // 2️⃣ …y descarta el resultado
.BindAsync  (bdData => _repo.TryUpdateAsync(item: bdData, …, pk: pk))     // 3️⃣ actualiza el mapeado
```

El `TryFindAsync` sirve **solo como comprobación de existencia**: su resultado se ignora con `_ =>` y se persiste la entidad recién mapeada desde el DTO.

**El problema real**: `TryFindAsync` deja la entidad de la base de datos **con seguimiento** en el `DbContext`. Después, `TryUpdateAsync` recibe **otra instancia** con la misma clave. EF Core puede lanzar:

> *The instance of entity type 'Vino' cannot be tracked because another instance with the same key value for {'Id'} is already being tracked.*

Y para colmo, `TryUpdateAsync(item, notFoundErrorDetails, ct, pk)` del repositorio **vuelve a hacer un `TryFind` interno`, así que hay **dos búsquedas** para una sola actualización.

> ❗ **Es el defecto más importante de esta capa.** Si `UpdateAsync` con `pk` te falla con un error de seguimiento, usa la sobrecarga **sin `pk`**:
> ```csharp
> await _service.UpdateAsync(dto, ct);   // ✅ un solo Update, sin Find previo
> ```
> A cambio pierdes la comprobación de existencia (obtendrás un error de concurrencia en lugar de un 404 limpio).

### 2. ⚠️ Los mensajes de "no encontrado" no producen un 404 real

`BuildEntityNotFoundError` genera el diccionario con la clave **`"NotFound"`**:

```csharp
new Dictionary<string, object> { ["NotFound"] = "No data found for the …" }
```

Pero la capa HTTP busca la clave **`"ProblemsDetails"`** (la constante de `Helpers/Constants.cs`) para extraer el `StatusCode`.

| Llamada | Clave del diccionario | ¿Se traduce a 404? |
|---|---|---|
| `FindByIdAsync(ct, id)` | `"NotFound"` | ❌ No: será un 400 o 500 genérico |
| `FindByIdProblemsDetailsAsync(MlProblemDetails.NotFoundError(…), ct, id)` | `"ProblemsDetails"` | ✅ Sí |

> ❗ **Para obtener un 404 correcto, usa siempre las variantes `ProblemDetailsAsync` con `MlProblemDetails.NotFoundError(…)`:**
> ```csharp
> await _service.FindByIdProblemsDetailsAsync(
>           MlProblemDetails.NotFoundError(detail: $"El vino {id} no existe"),
>           ct, pk: id);
> ```

### 3. ⚠️ `Constants.ProblemsDetails` es de tipo `MemberName`, y `MlProblemDetails` no lo usa

```csharp
// Helpers/Constants.cs — público, tipo Name (value object)
public static Name ProblemsDetails => "ProblemsDetails";

// MlProblemDetails.cs — constante privada propia, tipo string
private const string ProblemsDetails = nameof(ProblemsDetails);
```

Hay **dos definiciones del mismo literal** con tipos distintos. Funcionan porque ambas valen `"ProblemsDetails"`, pero es una duplicación frágil: cambiar una sin la otra rompería la integración con la capa HTTP.

### 4. ⚠️ Inconsistencia en las claves de "no encontrado" del modo duplex

```csharp
// Modo simple: usa el nombre del DTO
typeof(TDto).Name.BuildEntityNotFoundError(pk)          // "No data found for the VinoDto table…"

// Modo duplex FindById: usa el nombre de la RESPUESTA
typeof(TResponse).Name.BuildEntityNotFoundError(pk)     // "…for the VinoResponse table…"

// Modo duplex Update/Delete: usa el nombre de la ENTIDAD
typeof(TEntity).Name.BuildEntityNotFoundError(pk)       // "…for the Vino table…"
```

Tres criterios distintos para el mismo concepto. Además, **ninguno es realmente el nombre de la tabla**: es el nombre del tipo.

### 5. ⚠️ `DeleteAsync` no permite personalizar el mensaje de éxito

```csharp
validBuildMessage: _ => $"The record was deleted successfully in the table corresponding to dto {typeof(TDto).Name}",
```

El parámetro `successMessageFactory` **no existe** en la firma de `DeleteAsync`, así que el mensaje está fijado. Las otras cuatro operaciones sí lo aceptan.

### 6. ⚠️ `DeleteAsync(dto, …)` usa `MapAsync` en lugar de `TryMapAsync`

Ya descrito en [Mapeo con Mapster](#mapeo-con-mapster): es la única operación cuyo mapeo **no está protegido**, por lo que una excepción de Mapster se propagaría en lugar de convertirse en `Fail`.

### 7. ⚠️ `errors.ToString()` en los mensajes de error por defecto

```csharp
failBuildMessage: errors => failMessageBuilder is null
                                ? $"An error occurred … Error: {errors.ToString()}"
                                : failMessageBuilder(errors);
```

Se llama a `ToString()` sobre el `MlErrorDetails`. Si el tipo no lo sobrescribe de forma útil, el log podría mostrar solo el nombre del tipo en lugar de los mensajes.

> 💡 **Pasa siempre `failMessageBuilder`** con `e => e.GetErrorsSummary()` para asegurarte de que el log contiene los mensajes reales.

### 8. ⚠️ `EnsureFp.That(pk, pk is not null && pk.Any(), …)` evalúa `pk.Any()` de forma anticipada

```csharp
EnsureFp.That(pk, pk is not null && pk.Any(), $"{nameof(pk)} can't be null or empty")
```

La condición se evalúa **antes** de llamar a `EnsureFp.That`, no dentro. El cortocircuito de `&&` evita la `NullReferenceException`, así que es correcto, pero significa que la comprobación **no forma parte del raíl**: si `pk` fuera un enumerable de un solo uso, ya se habría consumido. Con `object[]` no hay problema.

### 9. ⚠️ `Microsoft.Extensions.Configuration.Abstractions` se declara sin usarse

Está en el `.csproj` y en los `GlobalUsings`, pero **ninguna clase usa `IConfiguration`**. Residuo del `AddWebServices(this IServiceCollection, IConfiguration)` que quedó comentado en `RegisterServices`.

### 10. ⚠️ `GenService.cs` está vacío

Fichero de 0 bytes en `Services/`. No hay variante OOP del servicio.

### 11. ⚠️ La segunda mitad de `ICrudServiceFp.cs` está escrita en una sola línea por método

El contrato del modo simple está formateado con alineación cuidadosa; el del modo duplex, y las últimas dos firmas del simple, están en líneas de más de 300 caracteres con `= null` (sin `!`), lo que genera advertencias de nulabilidad. Cosmético.

### 12. ⚠️ No hay `CancellationToken` en la traza inicial

`LogMlResultInformationAsync` no recibe el `ct`, así que la primera traza se escribe aunque la operación ya esté cancelada. Detalle menor.

---

## ⚠️ Lo que NO incluye

> ⚠️ **No hay paginación.** `GetPagedAsync` trae **toda la tabla** y la mapea completa. Aunque [`EntityFrameworkCore`](../MoralesLarios.OOFP.EntityFrameworkCore/README.md) ofrece `IEfPagedRepository<T>`, esta capa depende solo de `IEfRepository<T>` y **no expone ningún método paginado**. En una tabla grande, `GetPagedAsync` es un problema de rendimiento serio.

> ⚠️ **No hay filtrado ni búsqueda.** No existe un `GetDataAsync(filter)`: solo `GetPagedAsync` y `FindByIdAsync`.

> ⚠️ **No hay validación integrada.** El servicio solo comprueba `NotNull`. No invoca [`Validation`](../MoralesLarios.OOFP.Validation/README.md) ni DataAnnotations: debes validar **antes** de llamarlo.

> ⚠️ **No hay operaciones por lotes.** No hay `CreateRangeAsync` ni equivalentes, aunque el repositorio los ofrece.

> ⚠️ **No hay transacciones.** Hereda la limitación de `EntityFrameworkCore`: cada operación confirma por su cuenta.

> ⚠️ **No hay caché.**

> ⚠️ **No hay autorización.** Las fábricas `UnauthorizedError` y `ForbiddenError` existen, pero **el servicio nunca las usa**: son para que las emplee tu código.

> ⚠️ **No hay proyecciones eficientes.** El mapeo a DTO ocurre **en memoria** tras traer la entidad completa: no se traduce a un `SELECT` de columnas concretas.

> ⚠️ **No hay tests unitarios propios.** El proyecto `MoralesLarios.OOFP.Application.Tests.Unit` existe como proyecto separado.

---

## Ejemplos prácticos

### El modelo de los ejemplos

```csharp
// Entidad de base de datos
public class Vino
{
    public int      Id           { get; set; }
    public string   Nombre       { get; set; } = string.Empty;
    public string   Bodega       { get; set; } = string.Empty;
    public int      Anyo         { get; set; }
    public DateTime FechaEntrada { get; set; }
}

// DTO único (modo simple)
public class VinoDto
{
    public int    Id     { get; set; }
    public string Nombre { get; set; } = string.Empty;
    public string Bodega { get; set; } = string.Empty;
    public int    Anyo   { get; set; }
}

// DTOs separados (modo duplex)
public class VinoRequest                    // sin Id: lo genera la BD
{
    public string Nombre { get; set; } = string.Empty;
    public string Bodega { get; set; } = string.Empty;
    public int    Anyo   { get; set; }
}

public class VinoResponse                   // con Id y fecha
{
    public int      Id           { get; set; }
    public string   Nombre       { get; set; } = string.Empty;
    public string   Bodega       { get; set; } = string.Empty;
    public int      Anyo         { get; set; }
    public DateTime FechaEntrada { get; set; }
}
```

### Ejemplo 1 — Configuración completa

```csharp
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(o => o.UseSqlServer(cs));

// Repositorios: una llamada por entidad
builder.Services.AddOofpRepositories<Vino, AppDbContext>();

// Servicios genéricos: una sola vez cada modo
builder.Services.AddCrudServicesFpWithoutRepositories();
builder.Services.AddCrudServicesDuplexFpWithoutRepositories();

var app = builder.Build();
```

### Ejemplo 2 — Uso directo del servicio genérico

```csharp
public class VinosAppService(ICrudServiceFp<Vino, VinoDto> _service)
{
    public Task<MlResult<IEnumerable<VinoDto>>> TodosAsync(CancellationToken ct)
        => _service.GetPagedAsync(ct);

    public Task<MlResult<VinoDto?>> BuscarAsync(int id, CancellationToken ct)
        => _service.FindByIdProblemsDetailsAsync(
                        MlProblemDetails.NotFoundError(detail: $"El vino {id} no existe"),
                        ct, pk: id);   // 🔑 así sí se traduce a 404

    public Task<MlResult<VinoDto>> CrearAsync(VinoDto dto, CancellationToken ct)
        => _service.CreateAsync(dto, ct);
}
```

### Ejemplo 3 — Modo duplex

```csharp
public class VinosDuplexService(ICrudServiceFp<Vino, VinoRequest, VinoResponse> _service)
{
    public Task<MlResult<VinoResponse>> CrearAsync(VinoRequest request, CancellationToken ct)
        => _service.CreateAsync(
                        request,
                        ct,
                        initialMessage     : $"Alta de vino: {request.Nombre}",
                        successMessageFactory: r => $"Vino creado con Id {r.Id}",
                        failMessageBuilder : e => $"Alta fallida: {e.GetErrorsSummary()}");
}
```

### Ejemplo 4 — Validación previa (el servicio no valida)

```csharp
using MoralesLarios.OOFP.Validation.FluentValidation;

public class VinosValidadosService(ICrudServiceFp<Vino, VinoDto> _service,
                                   IValidator<VinoDto>          _validator)
{
    public Task<MlResult<VinoDto>> CrearAsync(VinoDto dto, CancellationToken ct)
        => _validator.MlValidate(dto)                          // 1️⃣ valida primero
                     .BindAsync(v => _service.CreateAsync(v, ct));   // 2️⃣ y solo entonces crea
}
```

### Ejemplo 5 — Extender por herencia

```csharp
public class VinosServiceConReglas(IEfRepository<Vino>                          repo,
                                   ILogger<CrudServiceFp<Vino, VinoDto>>     logger)
    : CrudServiceFp<Vino, VinoDto>(repo, logger)
{
    public override Task<MlResult<VinoDto>> CreateAsync(
            VinoDto dto, CancellationToken ct = default!,
            string initialMessage = null!,
            Func<VinoDto, string> successMessageFactory = null!,
            Func<MlErrorDetails, string> failMessageBuilder = null!)
        => EnsureFp.That(dto, d => d.Anyo <= DateTime.Now.Year,
                         MlProblemDetails.UnprocessableContentError(
                             detail: "El año de la cosecha no puede ser futuro"))
                   .ToAsync()
                   .BindAsync(d => base.CreateAsync(d, ct, initialMessage,
                                                    successMessageFactory, failMessageBuilder));
}
```

Registro de la clase derivada (sustituye al genérico para esa entidad):

```csharp
builder.Services.AddScoped<ICrudServiceFp<Vino, VinoDto>, VinosServiceConReglas>();
```

### Ejemplo 6 — Errores HTTP con `MlProblemDetails`

```csharp
// 404 con detalle propio
MlProblemDetails.NotFoundError(detail: $"No existe el vino {id}");

// 409 al detectar un duplicado
MlProblemDetails.ConflictError(detail: $"Ya existe un vino llamado '{nombre}'");

// 400 con errores por campo
MlProblemDetails.BadRequestError(
    detail: "Datos inválidos",
    errors: new Dictionary<string, object>
    {
        ["Nombre"] = new[] { "El nombre es obligatorio" },
        ["Anyo"]   = new[] { "El año debe estar entre 1900 y el actual" }
    });

// Código arbitrario con tu propio type
MlProblemDetails.CreateProblemDetails(
    statusCode: 418,
    title     : "I'm a teapot",
    detail    : "Este endpoint no sirve café",
    type      : "https://api.miempresa.com/problems/teapot");
```

### Ejemplo 7 — ❌ Qué no hacer / ✅ qué hacer

**El registro:**

```csharp
// ❌ MAL: registrar el servicio y olvidar los repositorios de la entidad
services.AddCrudServicesFpWithoutRepositories();

// ✅ BIEN: los repositorios de cada entidad, y después el servicio
services.AddOofpRepositories<Vino, AppDbContext>();
services.AddCrudServicesFpWithoutRepositories();
```

**Obtener un 404 de verdad:**

```csharp
// ❌ MAL: la clave "NotFound" no la interpreta la capa HTTP
await _service.FindByIdAsync(ct, pk: id);

// ✅ BIEN: MlProblemDetails genera la clave "ProblemsDetails" con Status 404
await _service.FindByIdProblemsDetailsAsync(
                   MlProblemDetails.NotFoundError(detail: $"El vino {id} no existe"),
                   ct, pk: id);
```

**Modificar sin conflictos de seguimiento:**

```csharp
// ❌ MAL: hace TryFind + TryUpdate(con otro TryFind interno) → posible error de tracking
await _service.UpdateAsync(dto, ct, pk: dto.Id);

// ✅ BIEN: un solo Update, sin Find previo
await _service.UpdateAsync(dto, ct);
```

**Leer tablas grandes:**

```csharp
// ❌ MAL: AllAsync trae y mapea TODA la tabla
await _service.GetPagedAsync(ct);

// ✅ BIEN: pagina con el repositorio directamente
await _repoPaginado.TryGetDataPaginationAsync((1, 25), x => true, SortDirection.Ascending, x => x.Id, ct)
                   .MapAsync(p => p.Items.Adapt<IEnumerable<VinoDto>>());
```

**Validar antes de persistir:**

```csharp
// ❌ MAL: el servicio solo comprueba que no sea null
await _service.CreateAsync(dtoSinValidar, ct);

// ✅ BIEN: valida en el raíl y solo entonces crea
await _validator.MlValidate(dto).BindAsync(v => _service.CreateAsync(v, ct));
```

**Trazar el error real:**

```csharp
// ❌ MAL: el mensaje por defecto usa errors.ToString()
await _service.CreateAsync(dto, ct);

// ✅ BIEN: construye el mensaje con la descripción de los errores
await _service.CreateAsync(dto, ct,
                           failMessageBuilder: e => $"Alta fallida: {e.GetErrorsSummary()}");
```

**El `type` del ProblemDetails:**

```csharp
// ❌ MAL: usa la URL por defecto del autor de la librería
MlProblemDetails.NotFoundError(detail: "No existe");

// ✅ BIEN: un URI que identifique el tipo de problema en TU API
MlProblemDetails.NotFoundError(detail: "No existe",
                                type  : "https://api.miempresa.com/problems/not-found");
```

---

## Tabla de decisión rápida

| Necesito… | Uso |
|---|---|
| CRUD con un solo DTO | `ICrudServiceFp<TEntity, TDto>` |
| DTO de entrada ≠ de salida | `ICrudServiceFp<TEntity, TRequest, TResponse>` ✅ en APIs públicas |
| Listar todo | `GetPagedAsync(ct)` ⚠️ sin paginación |
| Buscar por PK con 404 correcto | `FindByIdProblemsDetailsAsync(MlProblemDetails.NotFoundError(…), ct, pk)` ✅ |
| Crear | `CreateAsync(dto, ct)` |
| Modificar sin problemas de tracking | `UpdateAsync(dto, ct)` ✅ sin `pk` |
| Modificar comprobando existencia | `UpdateAsync(dto, error, ct, …, pk)` ⚠️ ver particularidad 1 |
| Borrar por PK | `DeleteProblemDetailsAsync(error, ct, …, pk)` |
| Borrar una entidad que ya tengo | `DeleteAsync(dto, ct)` |
| Un error 400 con errores por campo | `MlProblemDetails.BadRequestError(…, validationResults)` |
| Un código de estado arbitrario | `MlProblemDetails.CreateProblemDetails(statusCode, …)` |
| Añadir reglas de negocio | Heredar de `CrudServiceFp<,>` y sobrescribir el método |
| Paginar, filtrar o proyectar | ❌ No disponible: usa `IEfPagedRepository<T>` directamente |
| Validar | ❌ No lo hace: usa [`Validation`](../MoralesLarios.OOFP.Validation/README.md) antes |
| Registrar | `AddCrudServicesFpWithoutRepositories()` ✅ (`Scoped`) |

---

## Mejores prácticas

1. **Usa el modo duplex en APIs públicas**: separa el DTO de entrada del de salida para no exponer `Id` ni campos internos.
2. **Registra con `AddCrudServicesFpWithoutRepositories()`**, que registra el servicio como `Scoped`, el único ciclo de vida admitido en la librería y el mismo que el del `DbContext`.
3. **No olvides `AddOofpRepositories<TEntity, TContext>()`** por cada entidad: el servicio resuelve `IEfRepository<TEntity>` por constructor.
4. **Usa siempre las variantes `ProblemDetailsAsync` con `MlProblemDetails`** si el error va a convertirse en respuesta HTTP. Las versiones cortas **no producen un 404 real**.
5. **Prefiere `UpdateAsync(dto, ct)` sin `pk`** para evitar el doble `Find` y los conflictos de seguimiento.
6. **No uses `GetPagedAsync` en tablas grandes**: no pagina. Baja al repositorio paginado y mapea con `Adapt`.
7. **Valida antes de llamar al servicio**, con [`Validation.FluentValidations`](../MoralesLarios.OOFP.Validation.FluentValidation/README.md) o [`Validation.Dataannotations`](../MoralesLarios.OOFP.Validation.DataAnnotations/README.md).
8. **Pasa `failMessageBuilder` con `e => e.GetErrorsSummary()`** para que el log contenga los mensajes reales.
9. **Pasa siempre tu propio `type`** en `MlProblemDetails`: el valor por defecto apunta al sitio del autor de la librería.
10. **Configura y compila los mapeos de Mapster al arrancar** (`TypeAdapterConfig.Global.Compile()`): los errores de mapeo se convierten en `Fail` silenciosos.
11. **Hereda y sobrescribe** para añadir reglas de negocio en lugar de escribir un servicio nuevo: todos los métodos son `virtual`.
12. **Personaliza `initialMessage`** con contexto útil (usuario, correlación): los mensajes por defecto son genéricos y en inglés.
13. **Si necesitas filtrado, proyecciones o transacciones, baja al repositorio.** Esta capa cubre el CRUD por clave, no las consultas.

---

## Resumen

- Servicio de aplicación **genérico** que implementa el CRUD completo sobre `IEfRepository<TEntity>`, mapeando entidad ⇄ DTO con **Mapster** y trazando **entrada y salida** de cada operación en el raíl de `MlResult<T>`.
- **Dos modos**: simple (`ICrudServiceFp<TEntity, TDto>`)
- Registro con tipos genéricos abiertos: **una sola llamada** sirve para todas las entidades.
- **`MlProblemDetails`**: 15 fábricas de `MlErrorDetails` con la estructura **RFC 7807** (400, 401, 403, 404, 409, 422, 429, 500…), más una sobrecarga que agrupa `ValidationResult` por propiedad.
- ❗ **Para obtener un 404 real, usa las variantes `ProblemDetailsAsync` con `MlProblemDetails.NotFoundError(…)`**: las versiones cortas generan la clave `"NotFound"`, que la capa HTTP no interpreta.
- ❗ **`UpdateAsync` hace dos búsquedas y descarta la entidad recuperada**, lo que puede provocar conflictos de seguimiento en EF Core. Prefiere `UpdateAsync(dto, ct)` sin `pk`.
- ⚠️ **No hay paginación, filtrado ni validación**: `GetPagedAsync` trae toda la tabla, y debes validar antes de llamar al servicio.
- ⚠️ **Detalles menores**: `DeleteAsync` no permite personalizar el mensaje de éxito, `DeleteAsync(dto)` usa `MapAsync` sin protección, y `GenService.cs` está vacío.
- **Todos los métodos son `virtual`**: extiende por herencia para añadir reglas de negocio.

---

## Ver también

### Navegación general

- [README de la solución completa](../../docs/architecture/solution-overview.md)
- [README del núcleo `MoralesLarios.OOFP`](../MoralesLarios.OOFP.Core/README.md)
- [Introducción general al núcleo funcional](../../docs/reference/core/1_Intro.md)

### Proyectos relacionados

- [`MoralesLarios.OOFP.EntityFrameworkCore`](../MoralesLarios.OOFP.EntityFrameworkCore/README.md) — 🔑 el repositorio que consume este servicio
- [`MoralesLarios.OOFP.Logging`](../MoralesLarios.OOFP.Logging/README.md) — 🔑 `LogMlResultInformationAsync`, `LogCompletedResultAsync`
- [`MoralesLarios.OOFP.AspNetCore.Results`](../MoralesLarios.OOFP.AspNetCore.Results/README.md) — convierte el `MlResult` y el `ProblemDetails` en respuesta HTTP
- [`MoralesLarios.OOFP.AspNetCore.Controllers`](../MoralesLarios.OOFP.AspNetCore.Controllers/README.md) — controladores base que usan este servicio
- [`MoralesLarios.OOFP.Validation`](../MoralesLarios.OOFP.Validation/README.md) — validar el DTO antes de llamar al servicio
- [`MoralesLarios.OOFP.Validation.DataAnnotations`](../MoralesLarios.OOFP.Validation.DataAnnotations/README.md) — 🔑 produce los `ValidationResult` de `BadRequestError`
- [`MoralesLarios.OOFP.Validation.FluentValidation`](../MoralesLarios.OOFP.Validation.FluentValidation/README.md) — validación fluida
- [`MoralesLarios.OOFP.Shared`](../MoralesLarios.OOFP.Shared/README.md) — tipos compartidos

### Documentación del núcleo útil aquí

- [`MlResult<T>` — el contenedor de éxito/error](../../docs/reference/core/core-types/MlResult.md)
- [`MlErrorDetails` — mensajes y detalles del error](../../docs/reference/core/core-types/MlResultErrors.md) 🔑 la base de `MlProblemDetails`
- [`Bind` — encadenar operaciones que pueden fallar](../../docs/reference/core/Bind/3_Bind.md)
- [`Map` — transformación con cortocircuito](../../docs/reference/core/Map/1_Map.md)
- [`TryMap` y `TryBind` — capturar excepciones en el raíl](../../docs/reference/core/Map/1_Map.md)
- [`EnsureFp` — validaciones de guarda](../../docs/reference/core/EnsureFp/EnsureFp.md)
- [Métodos asíncronos en el raíl](../../docs/reference/core/1_Intro.md#sufijos-de-asincronía) 🔑 todo el servicio es asíncrono
