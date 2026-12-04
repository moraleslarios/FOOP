# TapIfValid — Efectos secundarios solo en la rama válida

## Índice
1. [Introducción](#introducción)
2. [Firmas reales](#firmas-reales)
3. [Variantes asíncronas](#variantes-asíncronas)
4. [`TryTapIfValid` — cuando el efecto puede lanzar](#trytapifvalid--cuando-el-efecto-puede-lanzar)
5. [Ejemplos Prácticos](#ejemplos-prácticos)
6. [Mejores Prácticas](#mejores-prácticas)
7. [Comparación con las demás variantes](#comparación-con-las-demás-variantes)
8. [Resumen](#resumen)
9. [Ver también](#ver-también)

---

## Introducción

`TapIfValid` ejecuta una acción **únicamente si el resultado es válido** y devuelve **el mismo
`MlResult<T>`** que recibió, intacto. Si el resultado es fallido, la acción **no se ejecuta** y el
fallo se propaga sin cambios.

Es la variante de `Tap` que más se usa, porque el caso típico es: «cuando esto salga bien,
además quiero registrar / publicar / cachear algo».

```csharp
MlResult<Usuario> resultado = ObtenerUsuario(id)
    .TapIfValid(u => _log.LogInformation("Usuario {Id} recuperado", u.Id));

// Si ObtenerUsuario falló, el log NO se escribe y `resultado` sigue fallido.
```

**Lo que aporta frente a un `if`:**

```csharp
// ❌ Comprobación manual: rompe el encadenamiento y accede al valor directamente.
var r = ObtenerUsuario(id);
if (r.IsSuccess) _log.LogInformation("Usuario recuperado");   // ¿y el valor? Value es internal protected

// ✅ Encadenable y con el valor ya desempaquetado.
var r = ObtenerUsuario(id)
    .TapIfValid(u => _log.LogInformation("Usuario {Nombre} recuperado", u.Nombre));
```

> ⚠️ **Nota sobre `MlErrorDetails`.** Solo expone `Errors` (`IEnumerable<MlError>`) y `Details`
> (`Dictionary<string, object>`). **No existen** `AllErrors`, `FirstErrorMessage`, `Exception` ni
> `HasValue`. Para consultar los errores usa `GetErrorMessages()`, `GetErrorsSummary()`,
> `Errors.First().Message`, `GetException()` o `GetMetadataValue<T>()`.
> (`TapIfValid` no recibe los errores; esta nota aplica a las variantes hermanas
> [`3_TapIfFail.md`](3_TapIfFail.md).)

---

## Firmas reales

```csharp
// Síncrono
public static MlResult<T> TapIfValid<T>(this MlResult<T> source,
                                             Action<T>        actionValid)

// Con captura de excepciones
public static MlResult<T> TryTapIfValid<T>(this MlResult<T>        source,
                                               Action<T>               actionValid,
                                               Func<Exception, string> errorMessageBuilder)

public static MlResult<T> TryTapIfValid<T>(this MlResult<T> source,
                                               Action<T>        actionValid,
                                               string           exceptionAditionalMessage = null!)
```

**Comportamiento**:

| Estado de `source` | ¿Se ejecuta `actionValid`? | Resultado devuelto |
| --- | :---: | --- |
| Válido | Sí | El mismo `MlResult<T>` |
| Fallido | No | El mismo `MlResult<T>` (con sus errores) |
| Válido y `actionValid` lanza (`TapIfValid`) | Sí | La excepción **sube** |
| Válido y `actionValid` lanza (`TryTapIfValid`) | Sí | `MlResult<T>` **fallido**, con la excepción en `Details["Ex"]` |

---

## Variantes asíncronas

Existen las cuatro combinaciones de fuente y delegado, de modo que nunca hacen falta `await`
intermedios:

| Fuente | Delegado | Método |
| --- | --- | --- |
| `MlResult<T>` | `Action<T>` | `TapIfValid` |
| `MlResult<T>` | `Func<T, Task>` | `TapIfValidAsync` |
| `Task<MlResult<T>>` | `Action<T>` | `TapIfValidAsync` |
| `Task<MlResult<T>>` | `Func<T, Task>` | `TapIfValidAsync` |

```csharp
var resultado = await ObtenerPedidoAsync(id)
    .TapIfValidAsync(async p => await _bus.PublicarAsync(new PedidoLeido(p.Id)))
    .BindAsync(p => ValidarAsync(p));
```

Las variantes `TryTapIfValidAsync` cubren esas mismas cuatro combinaciones × las dos formas de
indicar el mensaje de error (`Func<Exception, string>` o `string`).

---

## `TryTapIfValid` — cuando el efecto puede lanzar

Un log en memoria no falla, pero **publicar en una cola, escribir en caché o llamar a un servicio
externo sí**. Ahí es donde entra `TryTapIfValid`:

```csharp
MlResult<Pedido> resultado = GuardarPedido(pedido)
    .TryTapIfValid(
        p  => _colaExterna.Publicar(p),                    // Puede lanzar
        ex => $"El pedido se guardó pero no se pudo publicar en la cola: {ex.Message}");
```

> ⚠️ **Decisión importante**: con `Try*`, si el efecto secundario falla el resultado pasa a ser
> **fallido**, aunque la operación principal hubiera ido bien. Elige según lo que signifique ese
> fallo para tu sistema:
>
> | El efecto secundario es… | Usa |
> | --- | --- |
> | Informativo (log, métrica) y su fallo es irrelevante | `TapIfValid` |
> | Necesario para la corrección (evento de dominio, invalidar caché) | `TryTapIfValid` |

Si omites `errorMessageBuilder` y `exceptionAditionalMessage`, se usa el mensaje por defecto
`DEFAULT_EX_ERROR_MESSAGE(ex)` de `Helpers/Constants.cs`.

---

## Ejemplos Prácticos

### Ejemplo 1: Cachear el resultado de una consulta

```csharp
public class RepositorioClientes
{
    private readonly ICache _cache;
    private readonly ILogger<RepositorioClientes> _log;

    public Task<MlResult<Cliente>> ObtenerAsync(Guid id)
        => ConsultarBaseDatosAsync(id)

            // Solo si se encontró: lo guardamos en caché y lo trazamos.
            .TapIfValidAsync(async c =>
            {
                await _cache.GuardarAsync($"cliente:{c.Id}", c, TimeSpan.FromMinutes(10));
                _log.LogDebug("Cliente {Id} cacheado", c.Id);
            })

            // Si no se encontró, esto sí se ejecuta (variante hermana).
            .TapIfFailAsync(errores =>
                _log.LogInformation("Cliente {Id} no encontrado: {E}",
                                    id, errores.GetErrorsSummary()));
}
```

### Ejemplo 2: Publicar eventos de dominio tras una escritura

```csharp
public Task<MlResult<Pedido>> ConfirmarAsync(Guid pedidoId)
    => ObtenerPedidoAsync(pedidoId)
        .BindAsync(p => ValidarConfirmableAsync(p))
        .BindAsync(p => MarcarConfirmadoAsync(p))

        // El evento es parte del contrato: si falla, queremos saberlo.
        .TryTapIfValidAsync(
            async p => await _bus.PublicarAsync(new PedidoConfirmado(p.Id, p.Importe)),
            ex => $"El pedido se confirmó pero el evento no se publicó: {ex.Message}")

        // La métrica es informativa: su fallo no debe romper nada.
        .TapIfValidAsync(p => _metricas.Incrementar("pedidos.confirmados"));
```

### Ejemplo 3: Medir la duración de una tubería

```csharp
public async Task<MlResult<Informe>> GenerarInformeAsync(Peticion peticion)
{
    var cronometro = Stopwatch.StartNew();

    return await CargarDatosAsync(peticion)
        .TapIfValidAsync(d => _log.LogDebug(
            "Datos cargados ({Filas} filas) en {Ms} ms", d.Filas.Count, cronometro.ElapsedMilliseconds))

        .BindAsync(d => CalcularAsync(d))
        .TapIfValidAsync(_ => _log.LogDebug(
            "Cálculos terminados en {Ms} ms", cronometro.ElapsedMilliseconds))

        .BindAsync(c => RenderizarAsync(c))
        .TapIfValidAsync(inf => _metricas.Registrar(
            "informe.generado", cronometro.ElapsedMilliseconds));
}
```

Cada `TapIfValidAsync` marca un **hito** de la tubería. Si alguno de los `BindAsync` falla, los
`TapIfValidAsync` posteriores simplemente no se ejecutan: no hace falta ni un `if`.

### Ejemplo 4: Encadenar varios efectos independientes

```csharp
var resultado = await RegistrarUsuarioAsync(dto)
    .TapIfValidAsync(async u => await _email.EnviarBienvenidaAsync(u.Email))
    .TapIfValidAsync(async u => await _crm.CrearContactoAsync(u))
    .TapIfValidAsync(     u  => _metricas.Incrementar("usuarios.registrados"));
```

Los tres se ejecutan en orden y **ninguno** modifica el resultado. Si prefieres que el fallo del
email sí cuente como error, cambia ese eslabón por `TryTapIfValidAsync`.

---

## Mejores Prácticas

### 1. Usa `TapIfValid` en lugar de `Tap` con un `if`

```csharp
// ❌
resultado.Tap(r => { if (r.IsSuccess) Notificar(); });

// ✅
resultado.TapIfValid(v => Notificar(v));
```

### 2. Un efecto por llamada

Encadenar varias llamadas cortas se lee mucho mejor que un delegado con cinco responsabilidades, y
permite decidir individualmente cuál necesita `Try*`.

### 3. No transformes dentro del delegado

Si el delegado necesita **devolver** algo, la operación correcta es `Map` (transformar) o `Bind`
(transformar pudiendo fallar), no `TapIfValid`.

### 4. No accedas a `Value` directamente

`MlResult<T>.Value` es `internal protected` a propósito. `TapIfValid` es precisamente uno de los
mecanismos previstos para trabajar con el valor de forma segura; los otros son `Map`, `Bind` y
`Match`.

---

## Comparación con las demás variantes

| Método | Se ejecuta si… | El delegado recibe |
| --- | --- | --- |
| `Tap` (2 delegados) | Siempre (una rama u otra) | `T` / `MlErrorDetails` |
| `Tap` (1 delegado) | Siempre | `MlResult<T>` completo |
| **`TapIfValid`** | **Solo si es válido** | **`T`** |
| `TapIfFail` | Solo si es fallido | `MlErrorDetails` |
| `TapIf` | El predicado se cumple | `T` |
| `TapIfFailWithValue` | Fallido y hay valor adjunto | `MlErrorDetails`, `TValue` |
| `TapIfFailWithException` | Fallido y hay excepción | `MlErrorDetails`, `Exception` |
| `TapIfFailWithoutException` | Fallido y **sin** excepción | `MlErrorDetails` |

---

## Resumen

- `TapIfValid` ejecuta una acción **solo cuando el resultado es válido** y devuelve el mismo
  `MlResult<T>` sin modificarlo.
- Si el resultado es fallido, la acción se omite y el fallo se propaga: no necesitas ningún `if`.
- `TryTapIfValid` captura las excepciones del delegado y las convierte en un fallo del
  `MlResult`, guardando la excepción en `Details["Ex"]`.
- Existen las cuatro combinaciones asíncronas (fuente sync/async × delegado sync/async).
- Es la forma idiomática de trabajar con el valor sin acceder a `Value`, que es `internal protected`.

## Ver también

- [`1_Tap.md`](1_Tap.md) — la familia completa y su visión general.
- [`3_TapIfFail.md`](3_TapIfFail.md) — el simétrico para la rama fallida.
- [`4_TapIfFailWithValue.md`](4_TapIfFailWithValue.md) — recuperar el valor adjunto al fallo.
- [`5_TapIfFailWithException.md`](5_TapIfFailWithException.md) — fallos con excepción.
- [`6_TapIfFailWithoutException.md`](6_TapIfFailWithoutException.md) — fallos de negocio puros.
- [`../Types/MlResultTapExtensions.md`](../core-types/MlResultTapExtensions.md) — referencia completa con el recuento de sobrecargas.
- [`../Map/1_Map.md`](../Map/1_Map.md) y [`../Bind/3_Bind.md`](../Bind/3_Bind.md) — cuando sí quieres transformar.