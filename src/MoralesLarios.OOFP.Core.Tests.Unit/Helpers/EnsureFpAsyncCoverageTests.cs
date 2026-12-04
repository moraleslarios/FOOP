using System.Reflection;

namespace MoralesLarios.OOFP.Core.Tests.Unit.Helpers;

public class EnsureFpAsyncCoverageTests
{

    [Fact]
    public void EverySynchronousRule_hasMatchingAsyncOverload()
    {
        var methods = typeof(EnsureFp).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly);
        var synchronousRules = methods.Where(method =>
            method.ReturnType.IsGenericType
            && method.ReturnType.GetGenericTypeDefinition() == typeof(MlResult<>)
            && !method.Name.EndsWith("Async", StringComparison.Ordinal));

        foreach (var synchronousRule in synchronousRules)
        {
            var hasAsyncCounterpart = methods.Any(asyncRule =>
                asyncRule.Name == $"{synchronousRule.Name}Async"
                && ReturnsMlResultTask(asyncRule.ReturnType)
                && asyncRule.GetGenericArguments().Length == synchronousRule.GetGenericArguments().Length
                && asyncRule.GetParameters().Select(parameter => Normalize(parameter.ParameterType))
                    .SequenceEqual(synchronousRule.GetParameters().Select(parameter => Normalize(parameter.ParameterType))));

            hasAsyncCounterpart.Should().BeTrue($"{synchronousRule} must have an equivalent Async overload");
        }
    }

    [Fact]
    public async Task AsyncCounterparts_preserveValidationResults()
    {
        var numberTask = EnsureFp.PositiveAsync(2, "Debe ser positivo");
        numberTask.IsCompleted.Should().BeTrue();
        (await numberTask).GetValueOrThrow().Should().Be(2);

        var textResult = await EnsureFp.MaxLengthAsync("texto", 3, "Demasiado largo");
        textResult.IsFailure.Should().BeTrue();
        textResult.GetFailureDetailsOrThrow().Errors.First().Message.Should().Be("Demasiado largo");

        var valuesResult = await EnsureFp.NoDuplicatesAsync(new[] { 1, 1 }, "Hay duplicados");
        valuesResult.IsFailure.Should().BeTrue();
        valuesResult.GetFailureDetailsOrThrow().Errors.First().Message.Should().Be("Hay duplicados");

        var identifierResult = await EnsureFp.NotEmptyGuidAsync(Guid.Empty, "Identificador vacío");
        identifierResult.IsFailure.Should().BeTrue();
        identifierResult.GetFailureDetailsOrThrow().Errors.First().Message.Should().Be("Identificador vacío");
    }

    [Fact]
    public async Task AsyncArgCounterpart_preservesCallerArgumentName()
    {
        var values = new[] { 1, 2 };

        var result = await EnsureFp.CountExactlyArgAsync(values, 3);

        result.IsFailure.Should().BeTrue();
        result.GetFailureDetailsOrThrow().Metadata[Constants.ParameterNameKey].Should().Be("values");
    }

    private static bool ReturnsMlResultTask(Type returnType)
        => returnType.IsGenericType
            && returnType.GetGenericTypeDefinition() == typeof(Task<>)
            && returnType.GetGenericArguments()[0].IsGenericType
            && returnType.GetGenericArguments()[0].GetGenericTypeDefinition() == typeof(MlResult<>);

    private static string Normalize(Type type)
    {
        if (type.IsGenericParameter) return $"!{type.GenericParameterPosition}";
        if (type.IsArray) return $"{Normalize(type.GetElementType()!)}[]";
        if (type.IsByRef) return $"{Normalize(type.GetElementType()!)}&";

        if (!type.IsGenericType) return type.FullName ?? type.Name;

        var genericTypeName = type.GetGenericTypeDefinition().FullName;
        var genericArguments = string.Join(",", type.GetGenericArguments().Select(Normalize));

        return $"{genericTypeName}<{genericArguments}>";
    }
}
