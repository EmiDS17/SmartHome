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

    [TestMethod]
    [DataRow("12abc", DisplayName = "WhenModelHasLessThan6Characters_ReturnsFalse")]
    [DataRow("1234abc", DisplayName = "WhenModelHasMoreThan6Characters_ReturnsFalse")]
    public void EsValido_WhenModelDoesNotHaveExactly6Characters_ReturnsFalse(string value)
    {
        // Arrange
        var model = new Modelo(value);

        // Act
        var act = _alphanumericalValidationService.EsValido(model);

        // Assert
        act.Should().BeFalse();
    }

    [TestMethod]
    public void EsValido_WhenModelDoesntStartWith3LettersAndEndsWith3Numbers_ReturnsFalse()
    {
        // Arrange
        var model = new Modelo("123abc");

        // Act
        var act = _alphanumericalValidationService.EsValido(model);

        // Assert
        act.Should().BeFalse();
    }

    [TestMethod]
    public void EsValido_WhenModelHasDesiredFormat_ReturnsTrue()
    {
        // Arrange
        var model = new Modelo("abc123");

        // Act
        var act = _alphanumericalValidationService.EsValido(model);

        // Assert
        act.Should().BeTrue();
    }
}
