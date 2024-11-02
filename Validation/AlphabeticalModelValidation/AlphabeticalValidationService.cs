using ModeloValidador.Abstracciones;

namespace AlphabeticalModelValidation;

public class AlphabeticalValidationService : IModeloValidador
{
    public bool EsValido(Modelo modelo)
    {
        if (modelo.Value.Any(c => !char.IsLetter(c)))
        {
            return false;
        }

        if (modelo.Value.Length != 6)
        {
            return false;
        }

        throw new NotImplementedException();
    }
}
