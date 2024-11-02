using System.Text.RegularExpressions;
using ModeloValidador.Abstracciones;

namespace AlphabeticalModelValidation;

public class AlphabeticalValidationService : IModeloValidador
{
    public bool EsValido(Modelo modelo)
    {
        return Regex.IsMatch(modelo.Value, @"^[A-Za-z]{6}$");
    }
}
