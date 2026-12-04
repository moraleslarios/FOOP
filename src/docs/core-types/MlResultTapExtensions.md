# `MlResultTapExtensions` (`Types/MlResultTapExtensions.cs`)

Familia para ejecutar **efectos laterales** (logs, métricas, auditoría, notificaciones, invalidación
de caché…) **sin modificar** el `MlResult` que recorre la tubería.

---

## Semántica

Todos los métodos `Tap*` devuelven **el mismo `MlResult` que recibieron**, intacto:

| Operación | Transforma el valor | Cambia el estado | Devuelve |
| --- | --- | --- | --- |
| [`Map`](MlResultMapExtensions.md) | Sí | No (salvo `Try*`) | `MlResult<TResult>` |
| [`Bind`](MlResultBindExtensions.md) | Sí | Sí | `MlResult<TResult>` |
| **`Tap`** | **No** | **No** | **`MlResult<T>` original** |
| [`Match`](MlResultMatchExtensions.md) | Sí | — (sale de la tubería) | `TResult` |

Esto lo convierte en el punto ideal para **instrumentar** una tubería sin contaminar su lógica:
puedes insertar y quitar `Tap` sin que el resto de la cadena cambie ni un tipo.

```csharp
// Insertar trazas no altera el tipo ni el flujo:
MlResult<Pedido> pedido = ObtenerPedido(id)
    .TapIfValid(p => _log.LogInformation("Pedido {Id} recuperado", p.Id))
    .TapIfFail (e => _log.LogWarning("Fallo al recuperar el pedido {Id}: {Errores}", id, e.GetErrorsSummary()));
```

---

## Métodos de la clase

| Método | Sobrecargas | Se ejecuta cuando… |
| --- | --- | --- |
| `Tap` | 2 | **Siempre**: recibe dos acciones, una para la rama válida y otra para la fallida. |
| `TapAsync` | 12 | Versiones asíncronas de `Tap` (origen y/o acciones asíncronas). |
| `TryTap` | 4 | Como `Tap`, capturando excepciones de las acciones. |
| `TryTapAsync` | 18 | Versiones asíncronas de `TryTap`. |
| `TapIf` | 1 | Según un **predicado** sobre el valor: ejecuta `actionTrue` o `actionFalse`. |
| `TryTapIf` | 2 | Idem con captura de excepciones. |
| `TapIfValid` | 1 | Solo si `IsSuccess`. Recibe el valor. |
| `TapIfValidAsync` | 4 | Versiones asíncronas. |
| `TryTapIfValid` / `TryTapIfValidAsync` | 2 / 8 | Idem con captura de excepciones. |
| `TapIfFail` | 1 | Solo si `IsFailure`. Recibe el `MlErrorDetails`. |
| `TapIfFailAsync` | 4 | Versiones asíncronas. |
| `TapFailAsync` | 2 | Variante asíncrona con nombre abreviado (sin `If`). |
| `TryTapFail` | 2 | Versión síncrona con captura de excepciones. |
| `TryTapFailAsync` | 4 | Versiones asíncronas. |
| `TryTapIfFailAsync` | 8 | Versiones asíncronas con el nombre completo. |
| `TapIfFailWithValue` | 1 | Solo si `IsFailure` **y** hay valor en `Details["Value"]`. |
| `TapIfFailWithValueAsync` | 4 | Versiones asíncronas. |
| `TryTapIfFailWithValue` / `...Async` | 2 / 8 | Idem con captura de excepciones. |
| `TapIfFailWithException` | 1 | Solo si `IsFailure` **y** hay excepción en `Details["Ex"]`. |
| `TapIfFailWithExceptionAsync` | 4 | Versiones asíncronas. |
| `TryTapIfFailWithException` / `...Async` | 2 / 8 | Idem con captura de excepciones. |
| `TapIfFailWithoutException` | 1 | Solo si `IsFailure` **y no** hay excepción (fallo de negocio). |
| `TapIfFailWithoutExceptionAsync` | 4 | Versiones asíncronas. |

> ⚠️ **Dos particularidades reales del código fuente:**
> - **No existe** una versión síncrona llamada `TryTapIfFail`; la síncrona se llama
>   **`TryTapFail`** (sin `If`). Las asíncronas existen con los dos nombres:
>   `TryTapFailAsync` y `TryTapIfFailAsync`.
> - **No existe** `TryTapIfFailWithoutException`: la familia `...WithoutException` solo tiene
>   variantes sin `Try`.

---

## Nombres de parámetros

Usar argumentos nombrados es especialmente útil en esta familia, porque varias sobrecargas reciben
dos acciones del mismo aspecto:

| Método | Parámetros |
| --- | --- |
| `Tap` | `actionValid`, `actionFail` |
| `TapAsync` | `actionValidAsync`, `actionFailAsync` |
| `TapIf` | `condition`, `actionTrue`, `actionFalse` |
| `TapIfValid` | `actionValid` |
| `TapIfFail` | `actionFail` |
| `TapIfFailWithValue` | `actionFailValue` |
| `TapIfFailWithException` | `actionFailException` |
| `TapIfFailWithoutException` | `actionFail` |
| Variantes `Try*` | añaden `errorMessageBuilder` (`Func<Exception, string>`) o `errorMessage` (`string`) |

---

## Ejemplos

### `Tap`: trazar ambas ramas de una vez

```csharp
MlResult<Pedido> pedido = ProcesarPedido(comanda)
    .Tap(actionValid: p => _log.LogInformation("Pedido {Id} procesado por {Total} €", p.Id, p.Total),
              actionFail : e => _log.LogError("Error procesando la comanda {Ref}: {Errores}",
                                              comanda.Referencia, e.GetErrorsSummary()));
```

### `TapAsync`: instrumentación asíncrona

```csharp
MlResult<Pedido> pedido = await ProcesarPedidoAsync(comanda)
    .TapAsync(actionValidAsync: async p => await _metricas.IncrementarAsync("pedidos.ok", p.Total),
                   actionFailAsync : async e => await _alertas.NotificarAsync("pedidos.error", e.GetErrorMessages()));
```

### `TapIfValid` / `TapIfFail`: una sola rama

Cuando solo te interesa un lado, estas variantes son más legibles que pasar una acción vacía:

```csharp
MlResult<Factura> factura = EmitirFactura(pedido)
    .TapIfValid(f => _cache.Invalidar($"facturas:{f.ClienteId}"))
    .TapIfFail (e => _log.LogWarning("Factura no emitida: {Errores}", e.GetErrorsSummary()));
```

### `TapIf`: efecto condicional sobre el valor

```csharp
MlResult<Pedido> pedido = ObtenerPedido(id)
    .TapIf(condition  : p => p.Total > 10_000m,
                actionTrue : p => _log.LogWarning("Pedido de importe elevado: {Id} ({Total} €)", p.Id, p.Total),
                actionFalse: p => _log.LogDebug("Pedido ordinario: {Id}", p.Id));
```

### `TryTap*`: cuando el propio efecto puede fallar

Escribir en un fichero, publicar en una cola o llamar a un servicio externo puede lanzar. Si no
quieres que un fallo de instrumentación tumbe la operación de negocio, usa la variante `Try*`: la
excepción se convierte en `Fail` y queda registrada en `Details["Ex"]`.

```csharp
MlResult<Pedido> pedido = ProcesarPedido(comanda)
    .TryTapFail(actionFail         : e  => _ficheroAuditoria.Escribir(e.GetErrorsSummary()),
                     errorMessageBuilder: ex => $"No se pudo auditar el fallo del pedido: {ex.Message}");
```

### `TapIfFailWithException`: reaccionar solo a errores técnicos

```csharp
MlResult<Cotizacion> cotizacion = await ObtenerCotizacionAsync(divisa)
    .TapIfFailWithExceptionAsync(async ex => await _telemetria.RegistrarExcepcionAsync(ex, new
     {
         Operacion = nameof(ObtenerCotizacionAsync),
         Divisa    = divisa
     }));
```

### `TapIfFailWithoutException`: reaccionar solo a errores de negocio

Complementario del anterior. Sirve para métricas de negocio, que no deben mezclarse con las de
infraestructura:

```csharp
MlResult<Cotizacion> cotizacion = await ObtenerCotizacionAsync(divisa)
    .TapIfFailWithoutExceptionAsync(async e => await _metricas.IncrementarAsync("cotizaciones.rechazadas"));
```

### `TapIfFailWithValue`: registrar la entrada que provocó el fallo

Requiere que un paso anterior haya guardado el valor en `Details["Value"]` (por ejemplo con
`AddValueIfFail` o `BindSaveValueInDetailsIfFailedFuncResult`):

```csharp
MlResult<Precio> precio = CalcularPrecio(articulo)
    .AddValueIfFail(articulo)
    .TapIfFailWithValue<Precio, Articulo>(art =>
        _log.LogError("No se pudo calcular el precio del artículo {Sku}", art.Sku));
```

---

## Ejemplo completo: tubería instrumentada de extremo a extremo

```csharp
public async Task<IActionResult> ConfirmarPedidoAsync(int pedidoId)
{
    using var actividad = _telemetria.IniciarActividad("ConfirmarPedido");

    return await _repo.ObtenerPedidoAsync(pedidoId)
        .TapIfValidAsync(async p => await _telemetria.MarcarAsync("pedido.cargado", p.Id))
        .MapEnsureAsync      (p => p.Estado == EstadoPedido.Pendiente, "El pedido no está pendiente")
        .BindAsync           (p => _stock.ReservarAsync(p.Lineas).MapAsync(_ => p))
        .TapIfFailWithExceptionAsync (async ex => await _alertas.CriticaAsync("stock.caido", ex))
        .TapIfFailWithoutExceptionAsync(async e  => await _metricas.IncrementarAsync("pedidos.rechazados"))
        .TryBindAsync        (funcAsync          : p  => _repo.ConfirmarAsync(p),
                              errorMessageBuilder: ex => $"Error al confirmar el pedido {pedidoId}: {ex.Message}")
        .TapIfValidAsync(async p => await _notificaciones.EnviarConfirmacionAsync(p))
        .MatchAsync          (valid: p       => Ok(new { p.Id, p.Estado }),
                              fail : errores => BadRequest(errores.GetErrorMessages()));
}
```

Observa que **todos los `Tap*` podrían eliminarse** y la tubería seguiría compilando y
funcionando igual: la instrumentación es completamente ortogonal a la lógica.

---

## Documentación detallada por concepto

- [1. `Tap`](../Tap/1_Tap.md)
- [2. `TapIfValid`](../Tap/2_TapIfValid.md)
- [3. `TapIfFail`](../Tap/3_TapIfFail.md)
- [4. `TapIfFailWithValue`](../Tap/4_TapIfFailWithValue.md)
- [5. `TapIfFailWithException`](../Tap/5_TapIfFailWithException.md)
- [6. `TapIfFailWithoutException`](../Tap/6_TapIfFailWithoutException.md)

## Ver también

- [`MlResultMapExtensions`](MlResultMapExtensions.md) — transformar el valor válido.
- [`MlResultBindExtensions`](MlResultBindExtensions.md) — encadenar operaciones que pueden fallar.
- [`MlResultMatchExtensions`](MlResultMatchExtensions.md) — salir de la tubería.
- [`MlErrorDetails`](MlResultErrors.md) — el objeto de error que reciben las acciones `fail`.
