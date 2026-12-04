// Copyright (c) 2023 Juan Francisco Morales Larios
// moraleslarios@gmail.com
// Licensed under the Apache License, Version 2.0

using System.Numerics;
using System.Runtime.CompilerServices;
using System.Text.RegularExpressions;

namespace MoralesLarios.OOFP.Helpers;

/// <summary>
/// Variantes asíncronas de las validaciones sincrónicas de <see cref="EnsureFp"/>.
/// Cada tarea se completa inmediatamente tras ejecutar la validación sincrónica.
/// Las sobrecargas tienen menor prioridad para preservar las variantes Async existentes.
/// </summary>
public static partial class EnsureFp
{

    /// <summary>Versión asíncrona de <see cref="All{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AllAsync<T>(       T                      value,
                                                params Func<T, MlResult<T>>[] validators)
        => Task.FromResult(All<T>(value, validators));

    /// <summary>Versión asíncrona de <see cref="All{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AllAsync<T>(T                                 value,
                                                IEnumerable<Func<T, MlResult<T>>> validators)
        => Task.FromResult(All<T>(value, validators));

    /// <summary>Versión asíncrona de <see cref="AllResults{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AllResultsAsync<T>(       T             value,
                                                       params MlResult<T>[] results)
        => Task.FromResult(AllResults<T>(value, results));

    /// <summary>Versión asíncrona de <see cref="AllOrFirst{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AllOrFirstAsync<T>(       T                      value,
                                                       params Func<T, MlResult<T>>[] validators)
        => Task.FromResult(AllOrFirst<T>(value, validators));

    /// <summary>Versión asíncrona de <see cref="AllOrFirst{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AllOrFirstAsync<T>(T                                 value,
                                                       IEnumerable<Func<T, MlResult<T>>> validators)
        => Task.FromResult(AllOrFirst<T>(value, validators));

    /// <summary>Versión asíncrona de <see cref="Any{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AnyAsync<T>(       T                      value,
                                                params Func<T, MlResult<T>>[] validators)
        => Task.FromResult(Any<T>(value, validators));

    /// <summary>Versión asíncrona de <see cref="Any{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> AnyAsync<T>(T                                 value,
                                                IEnumerable<Func<T, MlResult<T>>> validators)
        => Task.FromResult(Any<T>(value, validators));

    /// <summary>Versión asíncrona de <see cref="NotEmptyCollection{TCollection, T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<TCollection>> NotEmptyCollectionAsync<TCollection, T>(TCollection value,
                                                                                      string      errorMessage)
        where TCollection : IEnumerable<T>
        => Task.FromResult(NotEmptyCollection<TCollection, T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotEmptyCollection{TCollection, T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<TCollection>> NotEmptyCollectionAsync<TCollection, T>(TCollection    value,
                                                                                      MlErrorDetails errorsDetails)
        where TCollection : IEnumerable<T>
        => Task.FromResult(NotEmptyCollection<TCollection, T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotEmptyCollectionArg{TCollection, T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<TCollection>> NotEmptyCollectionArgAsync<TCollection, T>(TCollection                                       value,
                                                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where TCollection : IEnumerable<T>
        => Task.FromResult(NotEmptyCollectionArg<TCollection, T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="CountExactly{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountExactlyAsync<T>(IEnumerable<T> value,
                                                                      int            expectedCount,
                                                                      string         errorMessage)
        => Task.FromResult(CountExactly<T>(value, expectedCount, errorMessage));

    /// <summary>Versión asíncrona de <see cref="CountExactly{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountExactlyAsync<T>(IEnumerable<T> value,
                                                                      int            expectedCount,
                                                                      MlErrorDetails errorsDetails)
        => Task.FromResult(CountExactly<T>(value, expectedCount, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="CountExactlyArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountExactlyArgAsync<T>(IEnumerable<T>                                    value,
                                                                         int                                               expectedCount,
                                                                         [CallerArgumentExpression(nameof(value))] string? paramName     = null)
        => Task.FromResult(CountExactlyArg<T>(value, expectedCount, paramName));

    /// <summary>Versión asíncrona de <see cref="CountAtLeast{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountAtLeastAsync<T>(IEnumerable<T> value,
                                                                      int            minCount,
                                                                      string         errorMessage)
        => Task.FromResult(CountAtLeast<T>(value, minCount, errorMessage));

    /// <summary>Versión asíncrona de <see cref="CountAtLeast{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountAtLeastAsync<T>(IEnumerable<T> value,
                                                                      int            minCount,
                                                                      MlErrorDetails errorsDetails)
        => Task.FromResult(CountAtLeast<T>(value, minCount, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="CountAtLeastArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountAtLeastArgAsync<T>(IEnumerable<T>                                    value,
                                                                         int                                               minCount,
                                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(CountAtLeastArg<T>(value, minCount, paramName));

    /// <summary>Versión asíncrona de <see cref="CountAtMost{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountAtMostAsync<T>(IEnumerable<T> value,
                                                                     int            maxCount,
                                                                     string         errorMessage)
        => Task.FromResult(CountAtMost<T>(value, maxCount, errorMessage));

    /// <summary>Versión asíncrona de <see cref="CountAtMost{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountAtMostAsync<T>(IEnumerable<T> value,
                                                                     int            maxCount,
                                                                     MlErrorDetails errorsDetails)
        => Task.FromResult(CountAtMost<T>(value, maxCount, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="CountAtMostArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountAtMostArgAsync<T>(IEnumerable<T>                                    value,
                                                                        int                                               maxCount,
                                                                        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(CountAtMostArg<T>(value, maxCount, paramName));

    /// <summary>Versión asíncrona de <see cref="CountBetween{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountBetweenAsync<T>(IEnumerable<T> value,
                                                                      int            minCount,
                                                                      int            maxCount,
                                                                      string         errorMessage)
        => Task.FromResult(CountBetween<T>(value, minCount, maxCount, errorMessage));

    /// <summary>Versión asíncrona de <see cref="CountBetween{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountBetweenAsync<T>(IEnumerable<T> value,
                                                                      int            minCount,
                                                                      int            maxCount,
                                                                      MlErrorDetails errorsDetails)
        => Task.FromResult(CountBetween<T>(value, minCount, maxCount, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="CountBetweenArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> CountBetweenArgAsync<T>(IEnumerable<T>                                    value,
                                                                         int                                               minCount,
                                                                         int                                               maxCount,
                                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(CountBetweenArg<T>(value, minCount, maxCount, paramName));

    /// <summary>Versión asíncrona de <see cref="AllMatch{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> AllMatchAsync<T>(IEnumerable<T> value,
                                                                  Func<T, bool>  predicate,
                                                                  string         errorMessage)
        => Task.FromResult(AllMatch<T>(value, predicate, errorMessage));

    /// <summary>Versión asíncrona de <see cref="AllMatch{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> AllMatchAsync<T>(IEnumerable<T> value,
                                                                  Func<T, bool>  predicate,
                                                                  MlErrorDetails errorsDetails)
        => Task.FromResult(AllMatch<T>(value, predicate, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="AllMatchArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> AllMatchArgAsync<T>(IEnumerable<T>                                    value,
                                                                     Func<T, bool>                                     predicate,
                                                                     [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(AllMatchArg<T>(value, predicate, paramName));

    /// <summary>Versión asíncrona de <see cref="NoneMatch{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoneMatchAsync<T>(IEnumerable<T> value,
                                                                   Func<T, bool>  predicate,
                                                                   string         errorMessage)
        => Task.FromResult(NoneMatch<T>(value, predicate, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NoneMatch{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoneMatchAsync<T>(IEnumerable<T> value,
                                                                   Func<T, bool>  predicate,
                                                                   MlErrorDetails errorsDetails)
        => Task.FromResult(NoneMatch<T>(value, predicate, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NoneMatchArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoneMatchArgAsync<T>(IEnumerable<T>                                    value,
                                                                      Func<T, bool>                                     predicate,
                                                                      [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NoneMatchArg<T>(value, predicate, paramName));

    /// <summary>Versión asíncrona de <see cref="AnyMatch{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> AnyMatchAsync<T>(IEnumerable<T> value,
                                                                  Func<T, bool>  predicate,
                                                                  string         errorMessage)
        => Task.FromResult(AnyMatch<T>(value, predicate, errorMessage));

    /// <summary>Versión asíncrona de <see cref="AnyMatch{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> AnyMatchAsync<T>(IEnumerable<T> value,
                                                                  Func<T, bool>  predicate,
                                                                  MlErrorDetails errorsDetails)
        => Task.FromResult(AnyMatch<T>(value, predicate, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="AnyMatchArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> AnyMatchArgAsync<T>(IEnumerable<T>                                    value,
                                                                     Func<T, bool>                                     predicate,
                                                                     [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(AnyMatchArg<T>(value, predicate, paramName));

    /// <summary>Versión asíncrona de <see cref="NoDuplicates{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoDuplicatesAsync<T>(IEnumerable<T>        value,
                                                                      string                errorMessage,
                                                                      IEqualityComparer<T>? comparer     = null)
        => Task.FromResult(NoDuplicates<T>(value, errorMessage, comparer));

    /// <summary>Versión asíncrona de <see cref="NoDuplicates{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoDuplicatesAsync<T>(IEnumerable<T>        value,
                                                                      MlErrorDetails        errorsDetails,
                                                                      IEqualityComparer<T>? comparer      = null)
        => Task.FromResult(NoDuplicates<T>(value, errorsDetails, comparer));

    /// <summary>Versión asíncrona de <see cref="NoDuplicatesArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoDuplicatesArgAsync<T>(IEnumerable<T>                                    value,
                                                                         IEqualityComparer<T>?                             comparer  = null,
                                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NoDuplicatesArg<T>(value, comparer, paramName));

    /// <summary>Versión asíncrona de <see cref="NoNullItems{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoNullItemsAsync<T>(IEnumerable<T> value,
                                                                     string         errorMessage)
        => Task.FromResult(NoNullItems<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NoNullItems{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoNullItemsAsync<T>(IEnumerable<T> value,
                                                                     MlErrorDetails errorsDetails)
        => Task.FromResult(NoNullItems<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NoNullItemsArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NoNullItemsArgAsync<T>(IEnumerable<T>                                    value,
                                                                        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NoNullItemsArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="ContainsItem{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> ContainsItemAsync<T>(IEnumerable<T>        value,
                                                                      T                     item,
                                                                      string                errorMessage,
                                                                      IEqualityComparer<T>? comparer     = null)
        => Task.FromResult(ContainsItem<T>(value, item, errorMessage, comparer));

    /// <summary>Versión asíncrona de <see cref="ContainsItem{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> ContainsItemAsync<T>(IEnumerable<T>        value,
                                                                      T                     item,
                                                                      MlErrorDetails        errorsDetails,
                                                                      IEqualityComparer<T>? comparer      = null)
        => Task.FromResult(ContainsItem<T>(value, item, errorsDetails, comparer));

    /// <summary>Versión asíncrona de <see cref="ContainsItemArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> ContainsItemArgAsync<T>(IEnumerable<T>                                    value,
                                                                         T                                                 item,
                                                                         IEqualityComparer<T>?                             comparer  = null,
                                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(ContainsItemArg<T>(value, item, comparer, paramName));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T            value,
                                                 bool         condition,
                                                 Func<string> errorMessageBuilder)
        => Task.FromResult(That<T>(value, condition, errorMessageBuilder));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T                    value,
                                                 bool                 condition,
                                                 Func<MlErrorDetails> errorsDetailsBuilder)
        => Task.FromResult(That<T>(value, condition, errorsDetailsBuilder));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T             value,
                                                 Func<T, bool> predicate,
                                                 string        errorMessage)
        => Task.FromResult(That<T>(value, predicate, errorMessage));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T              value,
                                                 Func<T, bool>  predicate,
                                                 MlErrorDetails errorsDetails)
        => Task.FromResult(That<T>(value, predicate, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T             value,
                                                 Func<T, bool> predicate,
                                                 Func<string>  errorMessageBuilder)
        => Task.FromResult(That<T>(value, predicate, errorMessageBuilder));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T                    value,
                                                 Func<T, bool>        predicate,
                                                 Func<MlErrorDetails> errorsDetailsBuilder)
        => Task.FromResult(That<T>(value, predicate, errorsDetailsBuilder));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T               value,
                                                 Func<T, bool>   predicate,
                                                 Func<T, string> errorMessageBuilder)
        => Task.FromResult(That<T>(value, predicate, errorMessageBuilder));

    /// <summary>Versión asíncrona de <see cref="That{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatAsync<T>(T                       value,
                                                 Func<T, bool>           predicate,
                                                 Func<T, MlErrorDetails> errorsDetailsBuilder)
        => Task.FromResult(That<T>(value, predicate, errorsDetailsBuilder));

    /// <summary>Versión asíncrona de <see cref="TryThat{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> TryThatAsync<T>(T                                                 value,
                                                    Func<T, bool>                                     predicate,
                                                    string                                            errorMessage,
                                                    [CallerArgumentExpression(nameof(value))] string? paramName    = null)
        => Task.FromResult(TryThat<T>(value, predicate, errorMessage, paramName));

    /// <summary>Versión asíncrona de <see cref="TryThat{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> TryThatAsync<T>(T                                                 value,
                                                    Func<T, bool>                                     predicate,
                                                    MlErrorDetails                                    errorsDetails,
                                                    [CallerArgumentExpression(nameof(value))] string? paramName     = null)
        => Task.FromResult(TryThat<T>(value, predicate, errorsDetails, paramName));

    /// <summary>Versión asíncrona de <see cref="TryThat{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> TryThatAsync<T>(T                                                 value,
                                                    Func<T, bool>                                     predicate,
                                                    Func<Exception, string>                           errorMessageBuilder,
                                                    [CallerArgumentExpression(nameof(value))] string? paramName           = null)
        => Task.FromResult(TryThat<T>(value, predicate, errorMessageBuilder, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNullArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNullArgAsync<T>(T                                                 value,
                                                       [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotNullArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotEmptyArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<IEnumerable<T>>> NotEmptyArgAsync<T>(IEnumerable<T>                                    value,
                                                                     [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotEmptyArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNullEmptyOrWhitespaceArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotNullEmptyOrWhitespaceArgAsync(string                                            value,
                                                                          [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotNullEmptyOrWhitespaceArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="ThatArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatArgAsync<T>(T                                                 value,
                                                    bool                                              condition,
                                                    [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(ThatArg<T>(value, condition, paramName));

    /// <summary>Versión asíncrona de <see cref="ThatArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> ThatArgAsync<T>(T                                                 value,
                                                    Func<T, bool>                                     predicate,
                                                    [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(ThatArg<T>(value, predicate, paramName));

    /// <summary>Versión asíncrona de <see cref="GreaterThan{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> GreaterThanAsync<T>(T      value,
                                                        T      limit,
                                                        string errorMessage)
        where T : IComparable<T>
        => Task.FromResult(GreaterThan<T>(value, limit, errorMessage));

    /// <summary>Versión asíncrona de <see cref="GreaterThan{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> GreaterThanAsync<T>(T              value,
                                                        T              limit,
                                                        MlErrorDetails errorsDetails)
        where T : IComparable<T>
        => Task.FromResult(GreaterThan<T>(value, limit, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="GreaterThanArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> GreaterThanArgAsync<T>(T                                                 value,
                                                           T                                                 limit,
                                                           [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
        => Task.FromResult(GreaterThanArg<T>(value, limit, paramName));

    /// <summary>Versión asíncrona de <see cref="GreaterOrEqual{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> GreaterOrEqualAsync<T>(T      value,
                                                           T      limit,
                                                           string errorMessage)
        where T : IComparable<T>
        => Task.FromResult(GreaterOrEqual<T>(value, limit, errorMessage));

    /// <summary>Versión asíncrona de <see cref="GreaterOrEqual{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> GreaterOrEqualAsync<T>(T              value,
                                                           T              limit,
                                                           MlErrorDetails errorsDetails)
        where T : IComparable<T>
        => Task.FromResult(GreaterOrEqual<T>(value, limit, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="GreaterOrEqualArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> GreaterOrEqualArgAsync<T>(T                                                 value,
                                                              T                                                 limit,
                                                              [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
        => Task.FromResult(GreaterOrEqualArg<T>(value, limit, paramName));

    /// <summary>Versión asíncrona de <see cref="LessThan{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> LessThanAsync<T>(T      value,
                                                     T      limit,
                                                     string errorMessage)
        where T : IComparable<T>
        => Task.FromResult(LessThan<T>(value, limit, errorMessage));

    /// <summary>Versión asíncrona de <see cref="LessThan{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> LessThanAsync<T>(T              value,
                                                     T              limit,
                                                     MlErrorDetails errorsDetails)
        where T : IComparable<T>
        => Task.FromResult(LessThan<T>(value, limit, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="LessThanArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> LessThanArgAsync<T>(T                                                 value,
                                                        T                                                 limit,
                                                        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
        => Task.FromResult(LessThanArg<T>(value, limit, paramName));

    /// <summary>Versión asíncrona de <see cref="LessOrEqual{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> LessOrEqualAsync<T>(T      value,
                                                        T      limit,
                                                        string errorMessage)
        where T : IComparable<T>
        => Task.FromResult(LessOrEqual<T>(value, limit, errorMessage));

    /// <summary>Versión asíncrona de <see cref="LessOrEqual{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> LessOrEqualAsync<T>(T              value,
                                                        T              limit,
                                                        MlErrorDetails errorsDetails)
        where T : IComparable<T>
        => Task.FromResult(LessOrEqual<T>(value, limit, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="LessOrEqualArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> LessOrEqualArgAsync<T>(T                                                 value,
                                                           T                                                 limit,
                                                           [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
        => Task.FromResult(LessOrEqualArg<T>(value, limit, paramName));

    /// <summary>Versión asíncrona de <see cref="InRange{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> InRangeAsync<T>(T      value,
                                                    T      min,
                                                    T      max,
                                                    string errorMessage)
        where T : IComparable<T>
        => Task.FromResult(InRange<T>(value, min, max, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InRange{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> InRangeAsync<T>(T              value,
                                                    T              min,
                                                    T              max,
                                                    MlErrorDetails errorsDetails)
        where T : IComparable<T>
        => Task.FromResult(InRange<T>(value, min, max, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="InRangeArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> InRangeArgAsync<T>(T                                                 value,
                                                       T                                                 min,
                                                       T                                                 max,
                                                       [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
        => Task.FromResult(InRangeArg<T>(value, min, max, paramName));

    /// <summary>Versión asíncrona de <see cref="OutOfRange{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> OutOfRangeAsync<T>(T      value,
                                                       T      min,
                                                       T      max,
                                                       string errorMessage)
        where T : IComparable<T>
        => Task.FromResult(OutOfRange<T>(value, min, max, errorMessage));

    /// <summary>Versión asíncrona de <see cref="OutOfRange{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> OutOfRangeAsync<T>(T              value,
                                                       T              min,
                                                       T              max,
                                                       MlErrorDetails errorsDetails)
        where T : IComparable<T>
        => Task.FromResult(OutOfRange<T>(value, min, max, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="OutOfRangeArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> OutOfRangeArgAsync<T>(T                                                 value,
                                                          T                                                 min,
                                                          T                                                 max,
                                                          [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : IComparable<T>
        => Task.FromResult(OutOfRangeArg<T>(value, min, max, paramName));

    /// <summary>Versión asíncrona de <see cref="Positive{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> PositiveAsync<T>(T      value,
                                                     string errorMessage)
        where T : INumber<T>
        => Task.FromResult(Positive<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="Positive{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> PositiveAsync<T>(T              value,
                                                     MlErrorDetails errorsDetails)
        where T : INumber<T>
        => Task.FromResult(Positive<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="PositiveArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> PositiveArgAsync<T>(T                                                 value,
                                                        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumber<T>
        => Task.FromResult(PositiveArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNegative{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNegativeAsync<T>(T      value,
                                                        string errorMessage)
        where T : INumber<T>
        => Task.FromResult(NotNegative<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotNegative{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNegativeAsync<T>(T              value,
                                                        MlErrorDetails errorsDetails)
        where T : INumber<T>
        => Task.FromResult(NotNegative<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotNegativeArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNegativeArgAsync<T>(T                                                 value,
                                                           [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumber<T>
        => Task.FromResult(NotNegativeArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="Negative{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NegativeAsync<T>(T      value,
                                                     string errorMessage)
        where T : INumber<T>
        => Task.FromResult(Negative<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="Negative{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NegativeAsync<T>(T              value,
                                                     MlErrorDetails errorsDetails)
        where T : INumber<T>
        => Task.FromResult(Negative<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NegativeArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NegativeArgAsync<T>(T                                                 value,
                                                        [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumber<T>
        => Task.FromResult(NegativeArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotZero{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotZeroAsync<T>(T      value,
                                                    string errorMessage)
        where T : INumber<T>
        => Task.FromResult(NotZero<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotZero{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotZeroAsync<T>(T              value,
                                                    MlErrorDetails errorsDetails)
        where T : INumber<T>
        => Task.FromResult(NotZero<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotZeroArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotZeroArgAsync<T>(T                                                 value,
                                                       [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : INumber<T>
        => Task.FromResult(NotZeroArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNullOrEmpty"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotNullOrEmptyAsync(string value,
                                                             string errorMessage)
        => Task.FromResult(NotNullOrEmpty(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotNullOrEmpty"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotNullOrEmptyAsync(string         value,
                                                             MlErrorDetails errorsDetails)
        => Task.FromResult(NotNullOrEmpty(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotNullOrEmptyArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotNullOrEmptyArgAsync(string                                            value,
                                                                [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotNullOrEmptyArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="MaxLength"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MaxLengthAsync(string value,
                                                        int    maxLength,
                                                        string errorMessage)
        => Task.FromResult(MaxLength(value, maxLength, errorMessage));

    /// <summary>Versión asíncrona de <see cref="MaxLength"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MaxLengthAsync(string         value,
                                                        int            maxLength,
                                                        MlErrorDetails errorsDetails)
        => Task.FromResult(MaxLength(value, maxLength, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="MaxLengthArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MaxLengthArgAsync(string                                            value,
                                                           int                                               maxLength,
                                                           [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(MaxLengthArg(value, maxLength, paramName));

    /// <summary>Versión asíncrona de <see cref="MinLength"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MinLengthAsync(string value,
                                                        int    minLength,
                                                        string errorMessage)
        => Task.FromResult(MinLength(value, minLength, errorMessage));

    /// <summary>Versión asíncrona de <see cref="MinLength"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MinLengthAsync(string         value,
                                                        int            minLength,
                                                        MlErrorDetails errorsDetails)
        => Task.FromResult(MinLength(value, minLength, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="MinLengthArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MinLengthArgAsync(string                                            value,
                                                           int                                               minLength,
                                                           [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(MinLengthArg(value, minLength, paramName));

    /// <summary>Versión asíncrona de <see cref="LengthBetween"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> LengthBetweenAsync(string value,
                                                            int    minLength,
                                                            int    maxLength,
                                                            string errorMessage)
        => Task.FromResult(LengthBetween(value, minLength, maxLength, errorMessage));

    /// <summary>Versión asíncrona de <see cref="LengthBetween"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> LengthBetweenAsync(string         value,
                                                            int            minLength,
                                                            int            maxLength,
                                                            MlErrorDetails errorsDetails)
        => Task.FromResult(LengthBetween(value, minLength, maxLength, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="LengthBetweenArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> LengthBetweenArgAsync(string                                            value,
                                                               int                                               minLength,
                                                               int                                               maxLength,
                                                               [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(LengthBetweenArg(value, minLength, maxLength, paramName));

    /// <summary>Versión asíncrona de <see cref="LengthExactly"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> LengthExactlyAsync(string value,
                                                            int    length,
                                                            string errorMessage)
        => Task.FromResult(LengthExactly(value, length, errorMessage));

    /// <summary>Versión asíncrona de <see cref="LengthExactly"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> LengthExactlyAsync(string         value,
                                                            int            length,
                                                            MlErrorDetails errorsDetails)
        => Task.FromResult(LengthExactly(value, length, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="LengthExactlyArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> LengthExactlyArgAsync(string                                            value,
                                                               int                                               length,
                                                               [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(LengthExactlyArg(value, length, paramName));

    /// <summary>Versión asíncrona de <see cref="Matches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MatchesAsync(string value,
                                                      string pattern,
                                                      string errorMessage)
        => Task.FromResult(Matches(value, pattern, errorMessage));

    /// <summary>Versión asíncrona de <see cref="Matches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MatchesAsync(string         value,
                                                      string         pattern,
                                                      MlErrorDetails errorsDetails)
        => Task.FromResult(Matches(value, pattern, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="Matches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MatchesAsync(string value,
                                                      Regex  regex,
                                                      string errorMessage)
        => Task.FromResult(Matches(value, regex, errorMessage));

    /// <summary>Versión asíncrona de <see cref="Matches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MatchesAsync(string         value,
                                                      Regex          regex,
                                                      MlErrorDetails errorsDetails)
        => Task.FromResult(Matches(value, regex, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="MatchesArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MatchesArgAsync(string                                            value,
                                                         string                                            pattern,
                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(MatchesArg(value, pattern, paramName));

    /// <summary>Versión asíncrona de <see cref="MatchesArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> MatchesArgAsync(string                                            value,
                                                         Regex                                             regex,
                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(MatchesArg(value, regex, paramName));

    /// <summary>Versión asíncrona de <see cref="NotMatches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotMatchesAsync(string value,
                                                         string pattern,
                                                         string errorMessage)
        => Task.FromResult(NotMatches(value, pattern, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotMatches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotMatchesAsync(string         value,
                                                         string         pattern,
                                                         MlErrorDetails errorsDetails)
        => Task.FromResult(NotMatches(value, pattern, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotMatches"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotMatchesAsync(string value,
                                                         Regex  regex,
                                                         string errorMessage)
        => Task.FromResult(NotMatches(value, regex, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotMatchesArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotMatchesArgAsync(string                                            value,
                                                            string                                            pattern,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotMatchesArg(value, pattern, paramName));

    /// <summary>Versión asíncrona de <see cref="StartsWith"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> StartsWithAsync(string           value,
                                                         string           prefix,
                                                         string           errorMessage,
                                                         StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(StartsWith(value, prefix, errorMessage, comparisonType));

    /// <summary>Versión asíncrona de <see cref="StartsWith"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> StartsWithAsync(string           value,
                                                         string           prefix,
                                                         MlErrorDetails   errorsDetails,
                                                         StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(StartsWith(value, prefix, errorsDetails, comparisonType));

    /// <summary>Versión asíncrona de <see cref="StartsWithArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> StartsWithArgAsync(string                                            value,
                                                            string                                            prefix,
                                                            StringComparison                                  comparisonType = StringComparison.Ordinal,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName      = null)
        => Task.FromResult(StartsWithArg(value, prefix, comparisonType, paramName));

    /// <summary>Versión asíncrona de <see cref="EndsWith"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> EndsWithAsync(string           value,
                                                       string           suffix,
                                                       string           errorMessage,
                                                       StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(EndsWith(value, suffix, errorMessage, comparisonType));

    /// <summary>Versión asíncrona de <see cref="EndsWith"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> EndsWithAsync(string           value,
                                                       string           suffix,
                                                       MlErrorDetails   errorsDetails,
                                                       StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(EndsWith(value, suffix, errorsDetails, comparisonType));

    /// <summary>Versión asíncrona de <see cref="EndsWithArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> EndsWithArgAsync(string                                            value,
                                                          string                                            suffix,
                                                          StringComparison                                  comparisonType = StringComparison.Ordinal,
                                                          [CallerArgumentExpression(nameof(value))] string? paramName      = null)
        => Task.FromResult(EndsWithArg(value, suffix, comparisonType, paramName));

    /// <summary>Versión asíncrona de <see cref="ContainsText"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> ContainsTextAsync(string           value,
                                                           string           substring,
                                                           string           errorMessage,
                                                           StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(ContainsText(value, substring, errorMessage, comparisonType));

    /// <summary>Versión asíncrona de <see cref="ContainsText"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> ContainsTextAsync(string           value,
                                                           string           substring,
                                                           MlErrorDetails   errorsDetails,
                                                           StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(ContainsText(value, substring, errorsDetails, comparisonType));

    /// <summary>Versión asíncrona de <see cref="ContainsTextArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> ContainsTextArgAsync(string                                            value,
                                                              string                                            substring,
                                                              StringComparison                                  comparisonType = StringComparison.Ordinal,
                                                              [CallerArgumentExpression(nameof(value))] string? paramName      = null)
        => Task.FromResult(ContainsTextArg(value, substring, comparisonType, paramName));

    /// <summary>Versión asíncrona de <see cref="NotContainsText"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotContainsTextAsync(string           value,
                                                              string           substring,
                                                              string           errorMessage,
                                                              StringComparison comparisonType = StringComparison.Ordinal)
        => Task.FromResult(NotContainsText(value, substring, errorMessage, comparisonType));

    /// <summary>Versión asíncrona de <see cref="NotContainsTextArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> NotContainsTextArgAsync(string                                            value,
                                                                 string                                            substring,
                                                                 StringComparison                                  comparisonType = StringComparison.Ordinal,
                                                                 [CallerArgumentExpression(nameof(value))] string? paramName      = null)
        => Task.FromResult(NotContainsTextArg(value, substring, comparisonType, paramName));

    /// <summary>Versión asíncrona de <see cref="IsOneOf"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> IsOneOfAsync(string              value,
                                                      IEnumerable<string> allowedValues,
                                                      string              errorMessage,
                                                      StringComparer?     comparer      = null)
        => Task.FromResult(IsOneOf(value, allowedValues, errorMessage, comparer));

    /// <summary>Versión asíncrona de <see cref="IsOneOf"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> IsOneOfAsync(string              value,
                                                      IEnumerable<string> allowedValues,
                                                      MlErrorDetails      errorsDetails,
                                                      StringComparer?     comparer      = null)
        => Task.FromResult(IsOneOf(value, allowedValues, errorsDetails, comparer));

    /// <summary>Versión asíncrona de <see cref="IsOneOfArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> IsOneOfArgAsync(string                                            value,
                                                         IEnumerable<string>                               allowedValues,
                                                         StringComparer?                                   comparer      = null,
                                                         [CallerArgumentExpression(nameof(value))] string? paramName     = null)
        => Task.FromResult(IsOneOfArg(value, allowedValues, comparer, paramName));

    /// <summary>Versión asíncrona de <see cref="IsOneOf{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> IsOneOfAsync<T>(T                     value,
                                                    IEnumerable<T>        allowedValues,
                                                    string                errorMessage,
                                                    IEqualityComparer<T>? comparer      = null)
        => Task.FromResult(IsOneOf<T>(value, allowedValues, errorMessage, comparer));

    /// <summary>Versión asíncrona de <see cref="IsOneOfArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> IsOneOfArgAsync<T>(T                                                 value,
                                                       IEnumerable<T>                                    allowedValues,
                                                       IEqualityComparer<T>?                             comparer      = null,
                                                       [CallerArgumentExpression(nameof(value))] string? paramName     = null)
        => Task.FromResult(IsOneOfArg<T>(value, allowedValues, comparer, paramName));

    /// <summary>Versión asíncrona de <see cref="NotEmptyGuid"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Guid>> NotEmptyGuidAsync(Guid   value,
                                                         string errorMessage)
        => Task.FromResult(NotEmptyGuid(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotEmptyGuid"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Guid>> NotEmptyGuidAsync(Guid           value,
                                                         MlErrorDetails errorsDetails)
        => Task.FromResult(NotEmptyGuid(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotEmptyGuidArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Guid>> NotEmptyGuidArgAsync(Guid                                              value,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotEmptyGuidArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNullNotEmptyGuid"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Guid>> NotNullNotEmptyGuidAsync(Guid?  value,
                                                                string errorMessage)
        => Task.FromResult(NotNullNotEmptyGuid(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotNullNotEmptyGuid"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Guid>> NotNullNotEmptyGuidAsync(Guid?          value,
                                                                MlErrorDetails errorsDetails)
        => Task.FromResult(NotNullNotEmptyGuid(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotNullNotEmptyGuidArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Guid>> NotNullNotEmptyGuidArgAsync(Guid?                                             value,
                                                                   [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotNullNotEmptyGuidArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="IsDefined{TEnum}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<TEnum>> IsDefinedAsync<TEnum>(TEnum  value,
                                                              string errorMessage)
        where TEnum : struct, Enum
        => Task.FromResult(IsDefined<TEnum>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="IsDefined{TEnum}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<TEnum>> IsDefinedAsync<TEnum>(TEnum          value,
                                                              MlErrorDetails errorsDetails)
        where TEnum : struct, Enum
        => Task.FromResult(IsDefined<TEnum>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="IsDefinedArg{TEnum}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<TEnum>> IsDefinedArgAsync<TEnum>(TEnum                                             value,
                                                                 [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where TEnum : struct, Enum
        => Task.FromResult(IsDefinedArg<TEnum>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="InFuture"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTime>> InFutureAsync(DateTime value,
                                                         string   errorMessage)
        => Task.FromResult(InFuture(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InFuture"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTime>> InFutureAsync(DateTime       value,
                                                         MlErrorDetails errorsDetails)
        => Task.FromResult(InFuture(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="InFutureArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTime>> InFutureArgAsync(DateTime                                          value,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(InFutureArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="InPast"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTime>> InPastAsync(DateTime value,
                                                       string   errorMessage)
        => Task.FromResult(InPast(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InPast"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTime>> InPastAsync(DateTime       value,
                                                       MlErrorDetails errorsDetails)
        => Task.FromResult(InPast(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="InPastArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTime>> InPastArgAsync(DateTime                                          value,
                                                          [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(InPastArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="InFuture"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTimeOffset>> InFutureAsync(DateTimeOffset value,
                                                               string         errorMessage)
        => Task.FromResult(InFuture(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InFutureArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTimeOffset>> InFutureArgAsync(DateTimeOffset                                    value,
                                                                  [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(InFutureArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="InPast"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTimeOffset>> InPastAsync(DateTimeOffset value,
                                                             string         errorMessage)
        => Task.FromResult(InPast(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InPastArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateTimeOffset>> InPastArgAsync(DateTimeOffset                                    value,
                                                                [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(InPastArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="InFuture"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateOnly>> InFutureAsync(DateOnly value,
                                                         string   errorMessage)
        => Task.FromResult(InFuture(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InFutureArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateOnly>> InFutureArgAsync(DateOnly                                          value,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(InFutureArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="InPast"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateOnly>> InPastAsync(DateOnly value,
                                                       string   errorMessage)
        => Task.FromResult(InPast(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="InPastArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<DateOnly>> InPastArgAsync(DateOnly                                          value,
                                                          [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(InPastArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotDefault{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotDefaultAsync<T>(T      value,
                                                       string errorMessage)
        => Task.FromResult(NotDefault<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotDefault{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotDefaultAsync<T>(T              value,
                                                       MlErrorDetails errorsDetails)
        => Task.FromResult(NotDefault<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotDefaultArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotDefaultArgAsync<T>(T                                                 value,
                                                          [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(NotDefaultArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="IsAbsoluteUri"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Uri>> IsAbsoluteUriAsync(Uri    value,
                                                         string errorMessage)
        => Task.FromResult(IsAbsoluteUri(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="IsAbsoluteUri"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Uri>> IsAbsoluteUriAsync(Uri            value,
                                                         MlErrorDetails errorsDetails)
        => Task.FromResult(IsAbsoluteUri(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="IsAbsoluteUriArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Uri>> IsAbsoluteUriArgAsync(Uri                                               value,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(IsAbsoluteUriArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="IsValidUri"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Uri>> IsValidUriAsync(string  value,
                                                      string  errorMessage,
                                                      UriKind uriKind      = UriKind.Absolute)
        => Task.FromResult(IsValidUri(value, errorMessage, uriKind));

    /// <summary>Versión asíncrona de <see cref="IsValidUri"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Uri>> IsValidUriAsync(string         value,
                                                      MlErrorDetails errorsDetails,
                                                      UriKind        uriKind       = UriKind.Absolute)
        => Task.FromResult(IsValidUri(value, errorsDetails, uriKind));

    /// <summary>Versión asíncrona de <see cref="IsValidUriArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<Uri>> IsValidUriArgAsync(string                                            value,
                                                         UriKind                                           uriKind   = UriKind.Absolute,
                                                         [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(IsValidUriArg(value, uriKind, paramName));

    /// <summary>Versión asíncrona de <see cref="IsValidEmail"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> IsValidEmailAsync(string value,
                                                           string errorMessage)
        => Task.FromResult(IsValidEmail(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="IsValidEmail"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> IsValidEmailAsync(string         value,
                                                           MlErrorDetails errorsDetails)
        => Task.FromResult(IsValidEmail(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="IsValidEmailArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> IsValidEmailArgAsync(string                                            value,
                                                              [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(IsValidEmailArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="FileExists"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> FileExistsAsync(string value,
                                                         string errorMessage)
        => Task.FromResult(FileExists(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="FileExists"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> FileExistsAsync(string         value,
                                                         MlErrorDetails errorsDetails)
        => Task.FromResult(FileExists(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="FileExistsArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> FileExistsArgAsync(string                                            value,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(FileExistsArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="DirectoryExists"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> DirectoryExistsAsync(string value,
                                                              string errorMessage)
        => Task.FromResult(DirectoryExists(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="DirectoryExists"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> DirectoryExistsAsync(string         value,
                                                              MlErrorDetails errorsDetails)
        => Task.FromResult(DirectoryExists(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="DirectoryExistsArg"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<string>> DirectoryExistsArgAsync(string                                            value,
                                                                 [CallerArgumentExpression(nameof(value))] string? paramName = null)
        => Task.FromResult(DirectoryExistsArg(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNullValue{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNullValueAsync<T>(T?     value,
                                                         string errorMessage)
        where T : struct
        => Task.FromResult(NotNullValue<T>(value, errorMessage));

    /// <summary>Versión asíncrona de <see cref="NotNullValue{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNullValueAsync<T>(T?             value,
                                                         MlErrorDetails errorsDetails)
        where T : struct
        => Task.FromResult(NotNullValue<T>(value, errorsDetails));

    /// <summary>Versión asíncrona de <see cref="NotNullValueArg{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNullValueArgAsync<T>(T?                                                value,
                                                            [CallerArgumentExpression(nameof(value))] string? paramName = null)
        where T : struct
        => Task.FromResult(NotNullValueArg<T>(value, paramName));

    /// <summary>Versión asíncrona de <see cref="NotNullValueThat{T}"/>.</summary>
    [OverloadResolutionPriority(-1)]
    public static Task<MlResult<T>> NotNullValueThatAsync<T>(T?            value,
                                                             Func<T, bool> predicate,
                                                             string        errorMessage)
        where T : struct
        => Task.FromResult(NotNullValueThat<T>(value, predicate, errorMessage));

}
