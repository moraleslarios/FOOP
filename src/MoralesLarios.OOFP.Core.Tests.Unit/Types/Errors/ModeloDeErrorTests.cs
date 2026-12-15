// Copyright (c) 2023 Juan Francisco Morales Larios
// moraleslarios@gmail.com
// Licensed under the Apache License, Version 2.0

using System.ComponentModel;
using System.Reflection;
using MoralesLarios.OOFP.Types.Errors;

namespace MoralesLarios.OOFP.Core.Tests.Unit.Types.Errors;

/// <summary>
/// Pruebas del modelo de error: comprueban que el tipo heredado <c>ErrorMessage</c> está retirado
/// y que el espacio de nombres sólo expone los tipos canónicos.
/// </summary>
public class ModeloDeErrorTests
{
    [Fact]
    public void ModeloDeError_TiposPublicos_SonLosEsperados()
    {
        var esperados = new[]
        {
            nameof(MlError),
            nameof(MlErrorExtensions),
            nameof(MlErrorDetails),
            nameof(MlErrorDetailsExtensions),
            nameof(MlErrorDetailsActions),
            nameof(MlMetadataLookupFailureReason),
            nameof(MlResultFailureException)
        };

        var actuales = typeof(MlError).Assembly
                                      .GetExportedTypes()
                                      .Where(t => t.Namespace == typeof(MlError).Namespace)
                                      .Where(t => !t.IsNested)
                                      .Where(t => t.GetCustomAttribute<ObsoleteAttribute>() is null)
                                      .Select(t => t.Name)
                                      .OrderBy(n => n)
                                      .ToArray();

        actuales.Should().BeEquivalentTo(esperados);
    }
}
