using System.Text.RegularExpressions;
using ModeloValidador.Abstracciones;

namespace AlphabeticalModelValidation;

public partial class AlphabeticalValidationService : IModeloValidador
{
    [GeneratedRegex(@"^[A-Za-z]{6}$")]
    private static partial Regex MyRegex();

    public bool EsValido(Modelo modelo)
    {
        return MyRegex().IsMatch(modelo.Value);
    }
}
