namespace Gimnasio.Entities
{
    public class ValidacionException : Exception
    {
        public ValidacionException(string message) : base(message)
        {
        }
    }

    public class ReglaNegocioException : Exception
    {
        public ReglaNegocioException(string message) : base(message)
        {
        }
    }

    public class EntidadNoEncontradaException : Exception
    {
        public EntidadNoEncontradaException(string entityName, int id)
            : base($"No se encontró {entityName} con Id {id}.")
        {
        }
    }
}
