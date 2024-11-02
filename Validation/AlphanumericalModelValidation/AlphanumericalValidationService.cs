using ModeloValidador.Abstracciones;

namespace AlphanumericalModelValidation;

public class AlphanumericalValidationService : IModeloValidador
{
    public bool EsValido(Modelo modelo)
    {
        if (modelo.Value.All(char.IsLetter))
        {
            return false;
        }

        throw new NotImplementedException();
    }
}
