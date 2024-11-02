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

        if (modelo.Value.All(char.IsDigit))
        {
            return false;
        }

        if (modelo.Value.Length != 6)
        {
            return false;
        }

        if (!modelo.Value.Substring(0, 3).All(char.IsLetter) || !modelo.Value.Substring(3, 3).All(char.IsDigit))
        {
            return false;
        }

        throw new NotImplementedException();
    }
}
