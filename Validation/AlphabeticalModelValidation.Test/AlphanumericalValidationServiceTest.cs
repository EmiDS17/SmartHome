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

    [TestMethod]
    [DataRow("abcdefg", DisplayName = "WhenModelHasMoreThan6Letters_ReturnsFalse")]
    [DataRow("abcde", DisplayName = "WhenModelHasLessThan6Letters_ReturnsFalse")]
    public void EsValido_WhenModelDoesNotHaveExactly6Letters_ReturnsFalse(string value)
    {
        // Arrange
        var model = new Modelo(value);

        // Act
        var act = _alphabeticalValidationService.EsValido(model);

        // Assert
        act.Should().BeFalse();
    }

    [TestMethod]
    public void EsValido_WhenModelHasExactly6Letters_ReturnsTrue()
    {
        // Arrange
        var model = new Modelo("abcdef");

        // Act
        var act = _alphabeticalValidationService.EsValido(model);

        // Assert
        act.Should().BeTrue();
    }
}
