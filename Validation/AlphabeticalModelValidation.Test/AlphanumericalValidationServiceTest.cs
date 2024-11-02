using FluentAssertions;
using ModeloValidador.Abstracciones;

namespace AlphabeticalModelValidation.Test;

[TestClass]
public class AlphanumericalValidationServiceTest
{
    private AlphabeticalValidationService _alphabeticalValidationService = null!;

    [TestInitialize]
    public void Setup()
    {
        _alphabeticalValidationService = new AlphabeticalValidationService();
    }

    [TestMethod]
    public void EsValido_WhenModelDoesntHaveOnlyLetters_ReturnsFalse()
    {
        // Arrange
        var model = new Modelo("abc123");

        // Act
        var act = _alphabeticalValidationService.EsValido(model);

        // Assert
        act.Should().BeFalse();
    }
}
