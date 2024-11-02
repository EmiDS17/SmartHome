using FluentAssertions;
using ModeloValidador.Abstracciones;

namespace AlphanumericalModelValidation.Test;

[TestClass]
public class AlphanumericalValidationServiceTest
{
    private AlphanumericalValidationService _alphanumericalValidationService = null!;

    [TestInitialize]
    public void Setup()
    {
        _alphanumericalValidationService = new AlphanumericalValidationService();
    }

    [TestMethod]
    public void EsValido_WhenModelHasOnlyLetters_ReturnsFalse()
    {
        // Arrange
        var model = new Modelo("abcdef");

        // Act
        var act = _alphanumericalValidationService.EsValido(model);

        // Assert
        act.Should().BeFalse();
    }

    [TestMethod]
    public void EsValido_WhenModelHasOnlyNumbers_ReturnsFalse()
    {
        // Arrange
        var model = new Modelo("123456");

        // Act
        var act = _alphanumericalValidationService.EsValido(model);

        // Assert
        act.Should().BeFalse();
    }
}
