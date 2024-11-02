using System.Text.RegularExpressions;
using ModeloValidador.Abstracciones;

namespace AlphanumericalModelValidation;

public partial class AlphanumericalValidationService : IModeloValidador
{
    [GeneratedRegex(@"^[A-Za-z]{3}\d{3}$")]
    private static partial Regex MyRegex();

    public bool EsValido(Modelo modelo)
    {
        return MyRegex().IsMatch(modelo.Value);
    }
}
