using System.Text.RegularExpressions;
using ModeloValidador.Abstracciones;

namespace AlphanumericalModelValidation;

public class AlphanumericalValidationService : IModeloValidador
{
    public bool EsValido(Modelo modelo)
    {
        return Regex.IsMatch(modelo.Value, @"^[A-Za-z]{3}\d{3}$");
    }
}
