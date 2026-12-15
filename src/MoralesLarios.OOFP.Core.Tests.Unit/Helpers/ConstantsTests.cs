// Copyright (c) 2023 Juan Francisco Morales Larios
// moraleslarios@gmail.com
// Licensed under the Apache License, Version 2.0

using System.Reflection;

namespace MoralesLarios.OOFP.Core.Tests.Unit.Helpers;

/// <summary>
/// Tests de la epica 01 de la 2.1.1: constantes, literales de mensaje y nomenclatura.
/// Verifican que los nombres vigentes de <c>Constants</c> siguen siendo coherentes.
/// con el mismo valor y con un mecanismo de declaracion homogeneo.
/// </summary>
public class ConstantsTests
{

    #region US-01 · Erratas de los literales de mensaje

    [Fact]
    public void MlError_SinMensaje_UsaMensajePorDefecto()
    {
        MlError error = new("   ");

        error.Message.Should().Be(Constants.DefaultErrorMessage);
    }

    [Fact]
    public void Constants_DefaultErrorMessage_ComillasBalanceadas()
    {
        var simples = Constants.DefaultErrorMessage.Count(c => c == '\'');

        (simples % 2).Should().Be(0, "las comillas simples deben estar balanceadas");
    }

    [Fact]
    public void EnsureFpMessages_DefaultExceptionError_TieneEspacioTrasPunto()
    {
        var mensaje = EnsureFpMessages.DefaultExceptionError(new InvalidOperationException("boom"));

        mensaje.Should().NotContain(".More");
    }

    #endregion

    #region US-04 · DefaultExceptionError en EnsureFpMessages

    [Fact]
    public void EnsureFpMessages_DefaultExceptionError_FormatoCorrecto()
    {
        var ex = new InvalidOperationException("boom");

        var mensaje = EnsureFpMessages.DefaultExceptionError(ex);

        mensaje.Should().Be("An error occurred while executing the function. Error: boom. More info in 'Ex' details.");
    }

    [Fact]
    public void EnsureFpMessages_DefaultExceptionError_ExcepcionNula_LanzaArgumentNullException()
    {
        Action act = () => EnsureFpMessages.DefaultExceptionError(null!);

        act.Should().Throw<ArgumentNullException>().WithParameterName("ex");
    }

#endregion

    #region US-05 · Gemelos PascalCase

    [Fact]
    public void Constants_ClavesDeMetadatos_MecanismoHomogeneo()
    {
        string[] nombres =
        [
            nameof(Constants.DefaultErrorMessage),
            nameof(Constants.ExceptionMetadataKey),
            nameof(Constants.ValueMetadataKey),
            nameof(Constants.NotFoundKey),
            nameof(Constants.ParameterNameKey),
            nameof(Constants.FailedIndexesKey),
            nameof(Constants.ExpectedKey)
        ];

        foreach (var nombre in nombres)
        {
            var campo = typeof(Constants).GetField(nombre, BindingFlags.Public | BindingFlags.Static);

            campo.Should().NotBeNull($"'{nombre}' debe declararse como campo static readonly");
            campo!.IsInitOnly.Should().BeTrue($"'{nombre}' debe ser readonly");
            campo .IsLiteral .Should().BeFalse($"'{nombre}' no debe ser const: se hornearia en el consumidor");
        }
    }

    [Fact]
    public void Constants_NoDeclaraMetodosPropios()
    {
        var metodos = typeof(Constants).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly)
                                       .Where(m => !m.IsSpecialName)
                                       .Where(m => m.GetCustomAttribute<ObsoleteAttribute>() is null)
                                       .ToArray();

        metodos.Should().BeEmpty("Constants solo debe declarar valores, nunca logica");
    }

    #endregion

    #region US-06 · Literales centralizados

    [Fact]
    public void MlResult_ToString_ValorNulo_UsaRepresentacionCentralizada()
    {
        MlResult<string?> result = MlResult<string?>.Valid(null);

        result.ToString().Should().Be(EnsureFpMessages.NoValueRepresentation);
    }

    [Fact]
    public void MlErrorDetails_ToString_CabecerasCentralizadas()
    {
        var details = MlErrorDetails.FromErrorDetails("fallo", "clave", "valor");

        var texto = details.ToString();

        texto.Should().Contain(EnsureFpMessages.ErrorsSectionHeader);
        texto.Should().Contain(EnsureFpMessages.MetadataSectionHeader);
    }

    #endregion

}
