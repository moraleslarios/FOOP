// Copyright (c) 2023 Juan Francisco Morales Larios
// moraleslarios@gmail.com
// Licensed under the Apache License, Version 2.0

namespace MoralesLarios.OOFP.Types;
/// <summary>
/// Métodos de extensión que ejecutan acciones laterales sobre un <see cref="MlResult{T}"/> (registro, trazas, notificaciones) y devuelven el resultado de origen sin modificarlo.
/// </summary>
/// <remarks>
/// <b>Semántica de la familia <c>Try*</c></b> · los miembros cuyo nombre empieza por <c>Try</c>
/// (<c>TryTap</c> y sus variantes) envuelven la ejecución en un <c>try/catch</c> y convierten
/// la excepción capturada en un fallo de <see cref="MlResult{T}"/>. <b>No</b> devuelven
/// <see langword="bool"/> ni usan parámetros <c>out</c>, al contrario que <c>TryParse</c> o
/// <c>TryGetValue</c> de la BCL. Si necesita la forma de la BCL, use
/// <c>MlResult{T}.TryGetValue</c> o <c>MlResult{T}.TryGetErrors</c>.
/// <para>
/// <b>Semántica del sufijo <c>Async</c></b> · las sobrecargas <c>*Async</c> que reciben un origen
/// <see cref="MlResult{T}"/> sincrónico y un delegado sincrónico no realizan ninguna operación
/// asíncrona: devuelven una tarea <b>ya completada</b> y el sufijo existe únicamente para permitir
/// iniciar una cadena que continúa con combinadores asíncronos. Estas sobrecargas no admiten
/// cancelación.
/// </para>
/// </remarks>
public static partial class MlResultTapExtensions
{


    #region Tap





    /// <summary>
    /// Execute the actionSuccess if the source is valid, otherwise execute the actionFailure. Return same source every time.
    /// </summary>
    /// <typeparam name="T">Value type of the source result.</typeparam>
    /// <param name="source">Source result.</param>
    /// <param name="actionValid">Action executed when the source is valid.</param>
    /// <param name="actionFail">Action executed when the source is a failure.</param>
    /// <returns>The same <paramref name="source"/> result, unchanged.</returns>
    public static MlResult<T> Tap<T>(this MlResult<T>             source,
                                               Action<T>               actionValid,
                                               Action<MlErrorDetails> actionFail)
        => source.Match(
                            valid: x      => { actionValid(x)    ; return source; },
                            fail : errors => { actionFail(errors); return source; }
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this MlResult<T>                 source,
                                                                Func<T              , Task> actionValidAsync,
                                                                Func<MlErrorDetails, Task> actionFailAsync)
        => await source.MatchAsync(
                                        validAsync: async x      => { await actionValidAsync(x)    ; return source; },
                                        failAsync : async errors => { await actionFailAsync(errors); return source; }
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                Func<T              , Task> actionValidAsync,
                                                                Func<MlErrorDetails, Task> actionFailAsync)
        => await sourceAsync.MatchAsync(
                                            validAsync: async x      => { await actionValidAsync(x    ); return await sourceAsync; },
                                            failAsync : async errors => { await actionFailAsync(errors); return await sourceAsync; }
                                       );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                Action<T>                   actionValid,
                                                                Func<MlErrorDetails, Task> actionFailAsync)
        => await (await sourceAsync).TapAsync(actionValid.ToFuncTask(), actionFailAsync);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                Func<T              , Task> actionValidAsync,
                                                                Action<MlErrorDetails>     actionFail)
        => await (await sourceAsync).TapAsync(actionValidAsync, actionFail.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                Action<T>               actionValid,
                                                                Action<MlErrorDetails> actionFail)
        => await (await sourceAsync).TapAsync(actionValid.ToFuncTask(), actionFail.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this MlResult<T>                 source,
                                                                Action<T>                   actionValid,
                                                                Func<MlErrorDetails, Task> actionFailAsync)
        => await source.TapAsync(actionValid.ToFuncTask(), actionFailAsync);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this MlResult<T>                 source,
                                                                Func<T              , Task> actionValidAsync,
                                                                Action<MlErrorDetails>     actionFail)
        => await source.TapAsync(actionValidAsync, actionFail.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapAsync<T>(this MlResult<T>             source,
                                                         Action<T>               actionValid,
                                                         Action<MlErrorDetails> actionFail)
        => source.Tap(actionValid, actionFail).ToAsync();



    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> Tap<T>(this MlResult<T> source,
                                               Action      action)
        => source.Match(
                            valid: _ => { action(); return source; },
                            fail : _ => { action(); return source; }
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionAsync">Acción asíncrona que se ejecuta como efecto lateral.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this MlResult<T> source,
                                                                Func<Task> actionAsync)
        => await source.MatchAsync(
                                        validAsync: async _ => { await actionAsync(); return source; },
                                        failAsync : async _ => { await actionAsync(); return source; }
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionAsync">Acción asíncrona que se ejecuta como efecto lateral.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                Func<Task>        actionAsync)
        => await sourceAsync.MatchAsync(
                                            validAsync: async _ => { await actionAsync(); return await sourceAsync; },
                                            failAsync : async _ => { await actionAsync(); return await sourceAsync; }
                                       );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                Action            action)
        => await (await sourceAsync).TapAsync(action.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapAsync<T>(this MlResult<T> source,
                                                        Action            action)
        => source.Tap(action).ToAsync();





    /// <summary>
    /// Execute the actionSuccess if the source is valid, otherwise execute the actionFailure. Return same source every time.
    /// If an exception is thrown, the errorMessageBuilder is used to build the error message.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTap<T>(this MlResult<T>             source,
                                                  Action<T>               actionValid,
                                                  Action<MlErrorDetails> actionFail,
                                                  Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x      => actionValid.TryToMlResult(x, errorMessageBuilder),
                            fail : errors => MlResultConversions.TryToMlResultErrors<T>(actionFail, errors, errorMessageBuilder)
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTap<T>(this MlResult<T>             source,
                                                  Action<T>               actionValid,
                                                  Action<MlErrorDetails> actionFail,
                                                  string                  errorMessage = null!)
        => source.TryTap(actionValid, actionFail, _ => errorMessage!);



    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>                 source,
                                                                   Func<T, Task>               actionValidAsync,
                                                                   Func<MlErrorDetails, Task> actionFailAsync,
                                                                   Func<Exception, string>     errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: async x      => await actionValidAsync.TryToMlResultAsync         (x     , errorMessageBuilder),
                                        failAsync : async errors => await actionFailAsync .TryToMlResultErrorsAsync<T>(errors, errorMessageBuilder)
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>                 source,
                                                                   Func<T, Task>               actionValidAsync,
                                                                   Func<MlErrorDetails, Task> actionFailAsync,
                                                                   string                      errorMessage = null!)
        => await source.TryTapAsync(actionValidAsync, actionFailAsync, _ => errorMessage!);



    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                   Func<T, Task>               actionValidAsync,
                                                                   Func<MlErrorDetails, Task> actionFailAsync,
                                                                   Func<Exception, string>     errorMessageBuilder)
        => await sourceAsync.MatchAsync(
                                            validAsync: async x      => await actionValidAsync.TryToMlResultAsync        (x     , errorMessageBuilder),
                                            failAsync : async errors => await actionFailAsync.TryToMlResultErrorsAsync<T>(errors, errorMessageBuilder)
                                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                   Func<T, Task>               actionValidAsync,
                                                                   Func<MlErrorDetails, Task> actionFailAsync,
                                                                   string                      errorMessage = null!)
        => await sourceAsync.TryTapAsync(actionValidAsync, actionFailAsync, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                   Action<T>                   actionValid,
                                                                   Func<MlErrorDetails, Task> actionFailAsync,
                                                                   Func<Exception, string>     errorMessageBuilder)
        => await (await sourceAsync).TryTapAsync(actionValid.ToFuncTask(), actionFailAsync, errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                   Action<T>                   actionValid,
                                                                   Func<MlErrorDetails, Task> actionFailAsync,
                                                                   string                      errorMessage = null!)
        => await (await sourceAsync).TryTapAsync(actionValid.ToFuncTask(), actionFailAsync, errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                                   Func<T, Task>           actionValidAsync,
                                                                   Action<MlErrorDetails> actionFail,
                                                                   Func<Exception, string> errorMessageBuilder)
        => await source.TryTapAsync(actionValidAsync, actionFail.ToFuncTask(), errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                                   Func<T, Task>           actionValidAsync,
                                                                   Action<MlErrorDetails> actionFail,
                                                                   string                  errorMessage = null!)
        => await source.TryTapAsync(actionValidAsync, actionFail.ToFuncTask(), errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                                   Action<T>               actionValid,
                                                                   Action<MlErrorDetails> actionFail,
                                                                   Func<Exception, string> errorMessageBuilder)
        => await source.TryTapAsync(actionValid.ToFuncTask(), actionFail.ToFuncTask(), errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                                   Action<T>               actionValid,
                                                                   Action<MlErrorDetails> actionFail,
                                                                   string                  errorMessage = null!)
        => await source.TryTapAsync(actionValid.ToFuncTask(), actionFail.ToFuncTask(), errorMessage);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTap<T>(this MlResult<T>             source,
                                                  Action                  action,
                                                  Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x      => action.TryToMlResult(x, errorMessageBuilder),
                            fail : errors => MlResultConversions.TryToMlResultErrors<T>(action, errors, errorMessageBuilder)
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTap<T>(this MlResult<T>             source,
                                                  Action                  action,
                                                  string                  errorMessage = null!)
        => source.TryTap(action, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                   Action                  action,
                                                                   Func<Exception, string> errorMessageBuilder)
        => (await sourceAsync).TryTap(action, errorMessageBuilder);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                   Action            action,
                                                                   string            errorMessage = null!)
        => await sourceAsync.TryTapAsync(action, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionAsync">Acción asíncrona que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                                   Func<Task>              actionAsync,
                                                                   Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: async x      => await actionAsync.TryToMlResultAsync(x, errorMessageBuilder),
                                        failAsync : async errors => await actionAsync.TryToMlResultErrorsAsync<T>(errors, errorMessageBuilder)
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionAsync">Acción asíncrona que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this MlResult<T> source,
                                                                   Func<Task>  actionAsync,
                                                                   string      errorMessage = null!)
        => await source.TryTapAsync(actionAsync, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                            Action                  action,
                                                            Func<Exception, string> errorMessageBuilder)
        => source.TryTap(action, errorMessageBuilder).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="action">Acción que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapAsync<T>(this MlResult<T>             source,
                                                            Action                  action,
                                                            string                  errorMessage = null!)
        => source.TryTap(action, errorMessage).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionAsync">Acción asíncrona que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                   Func<Task>              actionAsync,
                                                                   Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapAsync(actionAsync, errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionAsync">Acción asíncrona que se ejecuta como efecto lateral.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                   Func<Task>  actionAsync,
                                                                   string      errorMessage = null!)
        => await (await sourceAsync).TryTapAsync(actionAsync, errorMessage);





    #endregion


    #region TapIf


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TapIf<T>(this MlResult<T>   source,
                                                 Func<T, bool> condition,
                                                 Action<T>     actionTrue,
                                                 Action<T>     actionFalse)
        => source.Match(
                            valid: x      => 
                                            { 
                                                if (condition(x)) actionTrue(x); else actionFalse(x);
                                                
                                                return source; 
                                            },
                            fail : MlResult<T>.Fail
                        );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TapIfAsync<T>(this MlResult<T>   source,
                                                                  Func<T, bool> condition,
                                                                  Func<T, Task> actionTrueAsync,
                                                                  Func<T, Task> actionFalseAsync)
        => await source.MatchAsync(
                                        validAsync: async x =>
                                                            {
                                                                if (condition(x)) await actionTrueAsync(x); else await actionFalseAsync(x);

                                                                return source;
                                                            },
                                        fail : MlResult<T>.Fail
                                   );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TapIfAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                  Func<T, bool>     condition,
                                                                  Func<T, Task>     actionTrueAsync,
                                                                  Func<T, Task>     actionFalseAsync)
        => await sourceAsync.MatchAsync(
                                            validAsync: async x      =>
                                            {
                                                if (condition(x)) await actionTrueAsync(x); else await actionFalseAsync(x);
                                                return await sourceAsync;
                                            },
                                            fail: MlResult<T>.Fail
                                       );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TapIfAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                  Func<T, bool>     condition,
                                                                  Action<T>         actionTrue,
                                                                  Func<T, Task>     actionFalseAsync)
        => await (await sourceAsync).TapIfAsync(condition, actionTrue.ToFuncTask(), actionFalseAsync);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TapIfAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                  Func<T, bool>     condition,
                                                                  Func<T, Task>     actionTrueAsync,
                                                                  Action<T>         actionFalse)
        => await (await sourceAsync).TapIfAsync(condition, actionTrueAsync, actionFalse.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TapIfAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                  Func<T, bool>     condition,
                                                                  Action<T>         actionTrue,
                                                                  Action<T>         actionFalse)
        => await (await sourceAsync).TapIfAsync(condition, actionTrue.ToFuncTask(), actionFalse.ToFuncTask());





    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIf<T>(this MlResult<T>             source,
                                                    Func<T, bool>           condition,
                                                    Action<T>               actionTrue,
                                                    Action<T>               actionFalse,
                                                    Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x => condition(x) ? actionTrue.TryToMlResult(x, errorMessageBuilder) : actionFalse.TryToMlResult(x, errorMessageBuilder),
                            fail :      MlResult<T>.Fail
                        );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIf<T>(this MlResult<T>   source,
                                                    Func<T, bool> condition,
                                                    Action<T>     actionTrue,
                                                    Action<T>     actionFalse,
                                                    string        errorMessage = null!)
        => source.TryTapIf(condition, actionTrue, actionFalse, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TryTapIfAsync<T>(this MlResult<T>             source,
                                                                     Func<T, bool>           condition,
                                                                     Func<T, Task>           actionTrueAsync,
                                                                     Action<T>               actionFalse,
                                                                     Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: async x => condition(x) ? await actionTrueAsync.TryToMlResultAsync(x, errorMessageBuilder) : actionFalse.TryToMlResult(x, errorMessageBuilder),
                                        fail      :            MlResult<T>.Fail
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalse">Acción a ejecutar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TryTapIfAsync<T>(this MlResult<T>   source,
                                                                     Func<T, bool> condition,
                                                                     Func<T, Task> actionTrueAsync,
                                                                     Action<T>     actionFalse,
                                                                     string        errorMessage = null!)
        => await source.TryTapIfAsync(condition, actionTrueAsync, actionFalse, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TryTapIfAsync<T>(this MlResult<T>             source,
                                                                     Func<T, bool>           condition,
                                                                     Func<T, Task>           actionTrueAsync,
                                                                     Func<T, Task>           actionFalseAsync,
                                                                     Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: async x => condition(x) ? await actionTrueAsync.TryToMlResultAsync(x, errorMessageBuilder) : await actionFalseAsync.TryToMlResultAsync(x, errorMessageBuilder),
                                        fail      :            MlResult<T>.Fail
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrueAsync">Función a aplicar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TryTapIfAsync<T>(this MlResult<T>   source,
                                                                     Func<T, bool> condition,
                                                                     Func<T, Task> actionTrueAsync,
                                                                     Func<T, Task> actionFalseAsync,
                                                                     string        errorMessage = null!)
        => await source.TryTapIfAsync(condition, actionTrueAsync, actionFalseAsync, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TryTapIfAsync<T>(this MlResult<T>             source,
                                                                     Func<T, bool>           condition,
                                                                     Action<T>               actionTrue,
                                                                     Func<T, Task>           actionFalseAsync,
                                                                     Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: async x => condition(x) ? actionTrue.TryToMlResult(x, errorMessageBuilder) : await actionFalseAsync.TryToMlResultAsync(x, errorMessageBuilder),
                                        fail      :            MlResult<T>.Fail
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>If</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="condition">Condición que debe cumplirse.</param>
    /// <param name="actionTrue">Acción a ejecutar.</param>
    /// <param name="actionFalseAsync">Función a aplicar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public async static Task<MlResult<T>> TryTapIfAsync<T>(this MlResult<T>   source,
                                                                     Func<T, bool> condition,
                                                                     Action<T>     actionTrue,
                                                                     Func<T, Task> actionFalseAsync,
                                                                     string        errorMessage = null!)
        => await source.TryTapIfAsync(condition, actionTrue, actionFalseAsync, _ => errorMessage!);



    #endregion




    #region TapIfValid



    /// <summary>
    /// Execute the actionSuccess if the source is valid, otherwise execute the actionFailure. Return same source every time.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TapIfValid<T>(this MlResult<T> source,
                                                      Action<T>   actionValid)
        => source.Match(
                            valid: x      => { actionValid(x); return source; },
                            fail : errors => source
                        );
    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfValidAsync<T>(this MlResult<T>   source,
                                                                       Func<T, Task> actionValidAsync)
        => await source.MatchAsync(
                                        validAsync: async x      => { await actionValidAsync(x); return source; },
                                        failAsync :       errors => source.ToAsync()
                                   );
    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfValidAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                       Func<T, Task>     actionValidAsync)
        => await sourceAsync.MatchAsync(
                                            validAsync: async x      => { await actionValidAsync(x); return await sourceAsync; },
                                            failAsync : async errors => await sourceAsync
                                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfValidAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                       Action<T>         actionValid)
        => await (await sourceAsync).TapIfValidAsync(actionValid.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapIfValidAsync<T>(this MlResult<T> source,
                                                                Action<T>         actionValid)
        => source.TapIfValid(actionValid).ToAsync();


    /// <summary>
    /// Execute the actionSuccess if the source is valid, otherwise execute the actionFailure. Return same source every time.
    /// If an exception is thrown, the errorMessageBuilder is used to build the error message.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIfValid<T>(this MlResult<T>             source,
                                                         Action<T>               actionValid,
                                                         Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x      => actionValid.TryToMlResult(x, errorMessageBuilder),
                            fail : errors => source
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIfValid<T>(this MlResult<T> source,
                                                         Action<T>   actionValid,
                                                         string      errorMessage = null!)
        => source.TryTapIfValid(actionValid, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfValidAsync<T>(this MlResult<T>             source,
                                                                          Func<T, Task>   actionValidAsync,
                                                                          Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: async x => await actionValidAsync.TryToMlResultAsync(x, errorMessageBuilder),
                                        failAsync : errors => source.ToAsync()
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfValidAsync<T>(this MlResult<T>   source,
                                                                          Func<T, Task> actionValidAsync,
                                                                          string        errorMessage = null!)
        => await source.TryTapIfValidAsync(actionValidAsync, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfValidAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                          Func<T, Task>           actionValidAsync,
                                                                          Func<Exception, string> errorMessageBuilder)
        => await sourceAsync.MatchAsync(
                                            validAsync: async x      => await actionValidAsync.TryToMlResultAsync(x, errorMessageBuilder),
                                            failAsync : async errors => await sourceAsync
                                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValidAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfValidAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                          Func<T, Task>     actionValidAsync,
                                                                          string            errorMessage = null!)
        => await sourceAsync.TryTapIfValidAsync(actionValidAsync, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfValidAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                          Action<T>               actionValid,
                                                                          Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapIfValidAsync(actionValid.ToFuncTask(), errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfValidAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                          Action<T>         actionValid,
                                                                          string            errorMessage = null!)
        => await (await sourceAsync).TryTapIfValidAsync(actionValid.ToFuncTask(), errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfValidAsync<T>(this MlResult<T>             source,
                                                                   Action<T>               actionValid,
                                                                   Func<Exception, string> errorMessageBuilder)
        => source.TryTapIfValid(actionValid, errorMessageBuilder).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es válido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionValid">Acción que se ejecuta cuando el resultado de origen es válido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfValidAsync<T>(this MlResult<T> source,
                                                                   Action<T>   actionValid,
                                                                   string      errorMessage = null!)
        => source.TryTapIfValid(actionValid, errorMessage).ToAsync();


    #endregion


    #region TapIfFail







    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TapIfFail<T>(this MlResult<T>             source,
                                                     Action<MlErrorDetails> actionFail)
        => source.Match(
                            valid: x      => x.ToMlResultValid(),
                            fail : errors => { actionFail(errors); return source; }
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailAsync<T>(this MlResult<T>                 source,
                                                                      Func<MlErrorDetails, Task> actionFailAsync)
        => await source.MatchAsync(
                                        validAsync:      x      => x.ToMlResultValid().ToAsync(),
                                        failAsync: async errors => { await actionFailAsync(errors); return source; }
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapFailAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                    Func<MlErrorDetails, Task> actionFailAsync)
        => await sourceAsync.MatchAsync(
                                            validAsync: async x      => await sourceAsync,
                                            failAsync : async errors => { await actionFailAsync(errors); return await sourceAsync; }
                                       );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapFailAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                    Action<MlErrorDetails> actionFail)
        => (await sourceAsync).TapIfFail(actionFail);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapIfFailAsync<T>(this MlResult<T>             source,
                                                               Action<MlErrorDetails> actionFail)
        => source.TapIfFail(actionFail).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                     Func<MlErrorDetails, Task> actionFailAsync)
        => await sourceAsync.TapFailAsync(actionFailAsync);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                     Action<MlErrorDetails> actionFail)
        => await sourceAsync.TapFailAsync(actionFail);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Captura cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapFail<T>(this MlResult<T>             source,
                                                      Action<MlErrorDetails> actionFail,
                                                      Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x      => x.ToMlResultValid(),
                            fail : errors => MlResultConversions.TryToMlResultErrors<T>(actionFail, errors, errorMessageBuilder)
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Captura cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapFail<T>(this MlResult<T>             source,
                                                      Action<MlErrorDetails> actionFail,
                                                      string                  errorMessage = null!)
        => source.TryTapFail(actionFail, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailAsync<T>(this MlResult<T>                 source,
                                                                         Func<MlErrorDetails, Task> actionFailAsync,
                                                                         Func<Exception, string>     errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: x => x.ToMlResultValid().ToAsync(),
                                        failAsync : async errors => await actionFailAsync.TryToMlResultErrorsAsync<T>(errors, errorMessageBuilder)
                                   );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailAsync<T>(this MlResult<T>                 source,
                                                                         Func<MlErrorDetails, Task> actionFailAsync,
                                                                         string                      errorMessage = null!)
        => await source.TryTapIfFailAsync(actionFailAsync, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapFailAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                       Func<MlErrorDetails, Task> actionFailAsync,
                                                                       Func<Exception, string>     errorMessageBuilder)
        => await sourceAsync.MatchAsync(
                                            validAsync:       x      => x.ToMlResultValidAsync(),
                                            failAsync : async errors => await actionFailAsync.TryToMlResultErrorsAsync<T>(errors, errorMessageBuilder)
                                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapFailAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                       Func<MlErrorDetails, Task> actionFailAsync,
                                                                       string                      errorMessage = null!)
        => await sourceAsync.TryTapFailAsync(actionFailAsync, _ => errorMessage!);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapFailAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                       Action<MlErrorDetails> actionFail,
                                                                       Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapIfFailAsync(actionFail.ToFuncTask(), errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo de
    /// <c>Fail</c>. Captura cualquier excepción producida y la convierte en un resultado fallido. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapFailAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                       Action<MlErrorDetails> actionFail,
                                                                       string                  errorMessage = null!)
        => await (await sourceAsync).TryTapIfFailAsync(actionFail.ToFuncTask(), errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfFailAsync<T>(this MlResult<T>             source,
                                                                  Action<MlErrorDetails> actionFail,
                                                                  Func<Exception, string> errorMessageBuilder)
        => source.TryTapFail(actionFail, errorMessageBuilder).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfFailAsync<T>(this MlResult<T>             source,
                                                                  Action<MlErrorDetails> actionFail,
                                                                  string                  errorMessage = null!)
        => source.TryTapFail(actionFail, errorMessage).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                        Func<MlErrorDetails, Task> actionFailAsync,
                                                                        Func<Exception, string>     errorMessageBuilder)
        => await sourceAsync.TryTapFailAsync(actionFailAsync, errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailAsync">Acción asíncrona que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                        Func<MlErrorDetails, Task> actionFailAsync,
                                                                        string                      errorMessage = null!)
        => await sourceAsync.TryTapFailAsync(actionFailAsync, errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                        Action<MlErrorDetails> actionFail,
                                                                        Func<Exception, string> errorMessageBuilder)
        => await sourceAsync.TryTapFailAsync(actionFail, errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido. Captura cualquier excepción producida y la convierte en un
    /// resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                        Action<MlErrorDetails> actionFail,
                                                                        string                  errorMessage = null!)
        => await sourceAsync.TryTapFailAsync(actionFail, errorMessage);


    #endregion


    #region TapIfFailWithValue





    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TapIfFailWithValue<T, TValue>(this MlResult<T>    source,
                                                                      Action<TValue> actionFailValue)
        => source.Match(
                            valid: x      => x.ToMlResultValid(),
                            fail : errors => errors.GetMetadataValue<TValue>()
                                                        .Bind(value =>
                                                        {
                                                            actionFailValue(value);

                                                            return source;
                                                        })
                        );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValueAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithValueAsync<T, TValue>(this MlResult<T>        source,
                                                                                       Func<TValue, Task> actionFailValueAsync)
        => await source.MatchAsync(
                                        validAsync: x      => x.ToMlResultValidAsync(),
                                        failAsync : errors => errors.GetMetadataValue<TValue>()
                                                                    .BindAsync(async value =>
                                                                    {
                                                                        await actionFailValueAsync(value);

                                                                        return source;
                                                                    })
                                    );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailValueAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithValueAsync<T, TValue>(this Task<MlResult<T>>  sourceAsync,
                                                                                       Func<TValue, Task> actionFailValueAsync)
        => await (await sourceAsync).TapIfFailWithValueAsync(actionFailValueAsync);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithValueAsync<T, TValue>(this Task<MlResult<T>> sourceAsync,
                                                                                       Action<TValue>    actionFailValue)
        => await (await sourceAsync).TapIfFailWithValueAsync(actionFailValue.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapIfFailWithValueAsync<T, TValue>(this MlResult<T>    source,
                                                                                 Action<TValue> actionFailValue)
        => source.TapIfFailWithValue<T, TValue>(actionFailValue).ToAsync();



    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIfFailWithValue<T, TValue>(this MlResult<T>             source,
                                                                         Action<TValue>          actionFailValue,
                                                                         Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x      => x.ToMlResultValid(),
                            fail : errors => errors.GetMetadataValue<TValue>()
                                                        .Bind(value =>
                                                        {
                                                            var actionResult = actionFailValue.TryToMlResult(value, errorMessageBuilder);

                                                            var result = actionResult.Match(
                                                                                                fail : errorDetails => source.FailureDetails.Merge(errorDetails).ToMlResultFail<T>(),
                                                                                                valid: _            => source
                                                                                            );

                                                            return result;
                                                        })
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIfFailWithValue<T, TValue>(this MlResult<T>    source,
                                                                         Action<TValue> actionFailValue,
                                                                         string         errorMessage = null!)
        => source.TryTapIfFailWithValue<T, TValue>(actionFailValue, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValueAsync">Función a aplicar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this MlResult<T>             source,
                                                                                          Func<TValue, Task>      actionFailValueAsync,
                                                                                          Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                            validAsync: x      => x.ToMlResultValidAsync(),
                            failAsync : errors => errors.GetMetadataValue<TValue>()
                                                        .BindAsync(async value =>
                                                        {
                                                            var actionResult = await actionFailValueAsync.TryToMlResultAsync(value, errorMessageBuilder);

                                                            var result = actionResult.Match(
                                                                                                fail : errorDetails => source.FailureDetails.Merge(errorDetails).ToMlResultFail<T>(),
                                                                                                valid: _            => source
                                                                                            );

                                                            return result;
                                                        })
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValueAsync">Función a aplicar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this MlResult<T>        source,
                                                                                          Func<TValue, Task> actionFailValueAsync,
                                                                                          string             errorMessage = null!)
        => await source.TryTapIfFailWithValueAsync(actionFailValueAsync, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailValueAsync">Función a aplicar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this Task<MlResult<T>>       sourceAsync,
                                                                                          Func<TValue, Task>      actionFailValueAsync,
                                                                                          Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapIfFailWithValueAsync(actionFailValueAsync, errorMessageBuilder);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailValueAsync">Función a aplicar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this Task<MlResult<T>>  sourceAsync,
                                                                                          Func<TValue, Task> actionFailValueAsync,
                                                                                          string             errorMessage = null!)
        => await (await sourceAsync).TryTapIfFailWithValueAsync(actionFailValueAsync, errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this Task<MlResult<T>>       sourceAsync,
                                                                                          Action<TValue>          actionFailValue,
                                                                                          Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapIfFailWithValueAsync(actionFailValue.ToFuncTask(), errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this Task<MlResult<T>> sourceAsync,
                                                                                          Action<TValue>    actionFailValue,
                                                                                          string            errorMessage = null!)
        => await (await sourceAsync).TryTapIfFailWithValueAsync(actionFailValue.ToFuncTask(), errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this MlResult<T>             source,
                                                                                    Action<TValue>          actionFailValue,
                                                                                    Func<Exception, string> errorMessageBuilder)
        => source.TryTapIfFailWithValue<T, TValue>(actionFailValue, errorMessageBuilder).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido, recuperando el valor almacenado en el detalle del error.
    /// Captura cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <typeparam name="TValue">Tipo del valor.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailValue">Valor sobre el que se opera.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfFailWithValueAsync<T, TValue>(this MlResult<T>    source,
                                                                                    Action<TValue> actionFailValue,
                                                                                    string         errorMessage = null!)
        => source.TryTapIfFailWithValue<T, TValue>(actionFailValue, errorMessage).ToAsync();


    #endregion


    #region TapIfFailWithException





    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TapIfFailWithException<T>(this MlResult<T>       source,
                                                                  Action<Exception> actionFailException)
        => source.Match(
                            valid: x      => x.ToMlResultValid(),
                            fail : errors => errors.GetException()
                                                                .Bind(exception =>
                                                                {
                                                                    actionFailException(exception);

                                                                    return source;
                                                                })
                        );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithExceptionAsync<T>(this MlResult<T>           source,
                                                                                   Func<Exception, Task> actionFailExceptionAsync)
        => await source.MatchAsync(
                                        validAsync: x      => x.ToMlResultValidAsync(),
                                        failAsync : errors => errors.GetExceptionAsync()
                                                                            .BindAsync(async exception =>
                                                                            {
                                                                                await actionFailExceptionAsync(exception);

                                                                                return source;
                                                                            })
                                    );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithExceptionAsync<T>(this Task<MlResult<T>>     sourceAsync,
                                                                                   Func<Exception, Task> actionFailExceptionAsync)
        => await (await sourceAsync).TapIfFailWithExceptionAsync(actionFailExceptionAsync);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithExceptionAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                                   Action<Exception> actionFailException)
        => await (await sourceAsync).TapIfFailWithExceptionAsync(actionFailException.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapIfFailWithExceptionAsync<T>(this MlResult<T>       source,
                                                                            Action<Exception> actionFailException)
        => source.TapIfFailWithException(actionFailException).ToAsync();



    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIfFailWithException<T>(this MlResult<T>             source,
                                                                     Action<Exception>       actionFailException,
                                                                     Func<Exception, string> errorMessageBuilder)
        => source.Match(
                            valid: x => x.ToMlResultValid(),
                            fail: errors => errors.GetException()
                                                        .Bind(exception =>
                                                        {
                                                            var actionResult = actionFailException.TryToMlResult(exception, errorMessageBuilder);

                                                            var result = actionResult.Match(
                                                                                                fail: errorDetails => source.FailureDetails.Merge(errorDetails).ToMlResultFail<T>(),
                                                                                                valid: _ => source
                                                                                            );

                                                            return result;
                                                        })
                        );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TryTapIfFailWithException<T>(this MlResult<T>       source,
                                                                     Action<Exception> actionFailException,
                                                                     string            errorMessage = null!)
        => source.TryTapIfFailWithException<T>(actionFailException, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this MlResult<T>             source,
                                                                                      Func<Exception, Task>   actionFailExceptionAsync,
                                                                                      Func<Exception, string> errorMessageBuilder)
        => await source.MatchAsync(
                                        validAsync: x => x.ToMlResultValidAsync(),
                                        failAsync : errors => errors.GetExceptionAsync()
                                                                    .BindAsync(async exception =>
                                                                    {
                                                                        var actionResult = await actionFailExceptionAsync.TryToMlResultAsync(exception, errorMessageBuilder);

                                                                        var result = await actionResult.MatchAsync(
                                                                                                            failAsync : async errorDetails => await source.FailureDetails.Merge(errorDetails).ToMlResultFailAsync<T>(),
                                                                                                            validAsync: async _            => await source.ToAsync()
                                                                                                        );

                                                                        return result;
                                                                    })
                                    );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this MlResult<T>            source,
                                                                                      Func<Exception, Task>  actionFailExceptionAsync,
                                                                                      string                 errorMessage = null!)
        => await source.TryTapIfFailWithExceptionAsync(actionFailExceptionAsync, _ => errorMessage!);


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                                      Func<Exception, Task>   actionFailExceptionAsync,
                                                                                      Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapIfFailWithExceptionAsync(actionFailExceptionAsync, errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this Task<MlResult<T>>      sourceAsync,
                                                                                      Func<Exception, Task>  actionFailExceptionAsync,
                                                                                      string                 errorMessage = null!)
        => await (await sourceAsync).TryTapIfFailWithExceptionAsync(actionFailExceptionAsync, errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                                      Action<Exception>       actionFailException,
                                                                                      Func<Exception, string> errorMessageBuilder)
        => await (await sourceAsync).TryTapIfFailWithExceptionAsync(actionFailException.ToFuncTask(), errorMessageBuilder);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this Task<MlResult<T>> sourceAsync,
                                                                                      Action<Exception> actionFailException,
                                                                                      string            errorMessage = null!)
        => await (await sourceAsync).TryTapIfFailWithExceptionAsync(actionFailException.ToFuncTask(), errorMessage);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <param name="errorMessageBuilder">Función a aplicar.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this MlResult<T>             source,
                                                                               Action<Exception>       actionFailException,
                                                                               Func<Exception, string> errorMessageBuilder)
        => source.TryTapIfFailWithException<T>(actionFailException, errorMessageBuilder).ToAsync();

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error contiene una excepción. Captura
    /// cualquier excepción producida y la convierte en un resultado fallido. Versión asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailException">Excepción capturada.</param>
    /// <param name="errorMessage">Mensaje descriptivo del error.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TryTapIfFailWithExceptionAsync<T>(this MlResult<T>       source,
                                                                               Action<Exception> actionFailException,
                                                                               string            errorMessage = null!)
        => source.TryTapIfFailWithException<T>(actionFailException, errorMessage).ToAsync();

    #endregion


    #region TapIfFailWithoutException


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error NO contiene una excepción.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static MlResult<T> TapIfFailWithoutException<T>(this MlResult<T>             source,
                                                                     Action<MlErrorDetails> actionFail)
        => source.Match(
                            valid: x             => x.ToMlResultValid(),
                            fail : errorsDetails => errorsDetails.GetException()
                                                                .BindIfFail( errorsResult =>
                                                                {
                                                                    actionFail(errorsDetails);

                                                                    return errorsResult;
                                                                })
                                                                .Bind( _ => source)
                        );


    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error NO contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithoutExceptionAsync<T>(this MlResult<T>                 source,
                                                                                      Func<MlErrorDetails, Task> actionFailExceptionAsync)
        => await source.MatchAsync(
                                        validAsync: x             => x.ToMlResultValidAsync(),
                                        failAsync : errorsDetails => errorsDetails.GetExceptionAsync()
                                                                                    .BindIfFailAsync(async errorsResult =>
                                                                                    {
                                                                                        await actionFailExceptionAsync(errorsDetails);

                                                                                        return errorsResult;
                                                                                    })
                                                                                    .BindAsync( _ => source.ToAsync())
                                    );

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error NO contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFailExceptionAsync">Función a aplicar.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithoutExceptionAsync<T>(this Task<MlResult<T>>           sourceAsync,
                                                                                      Func<MlErrorDetails, Task> actionFailExceptionAsync)
        => await (await sourceAsync).TapIfFailWithoutExceptionAsync(actionFailExceptionAsync);

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error NO contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="sourceAsync">Tarea que produce el resultado de origen.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.</returns>
    public static async Task<MlResult<T>> TapIfFailWithoutExceptionAsync<T>(this Task<MlResult<T>>       sourceAsync,
                                                                                      Action<MlErrorDetails> actionFail)
        => await (await sourceAsync).TapIfFailWithoutExceptionAsync(actionFail.ToFuncTask());

    /// <summary>
    /// Ejecuta una acción como efecto lateral y devuelve el resultado de origen sin modificarlo unicamente
    /// cuando el resultado de origen es fallido y su detalle de error NO contiene una excepción. Versión
    /// asíncrona.
    /// </summary>
    /// <typeparam name="T">Tipo del valor transportado por el resultado.</typeparam>
    /// <param name="source">Resultado de origen sobre el que se aplica la operación.</param>
    /// <param name="actionFail">Acción que se ejecuta cuando el resultado de origen es fallido.</param>
    /// <returns>
    /// Tarea que produce el resultado válido con el valor obtenido, o resultado fallido con los detalles del error.
    /// <para>
    /// La tarea devuelta <b>ya está completada</b>: este método no realiza ninguna operación
    /// asíncrona. El sufijo <c>Async</c> existe para permitir iniciar una cadena que continúa con
    /// combinadores asíncronos. No admite cancelación.
    /// </para>
    /// </returns>
    public static Task<MlResult<T>> TapIfFailWithoutExceptionAsync<T>(this MlResult<T>             source,
                                                                               Action<MlErrorDetails> actionFail)
        => source.TapIfFailWithoutException(actionFail).ToAsync();











    #endregion




}

