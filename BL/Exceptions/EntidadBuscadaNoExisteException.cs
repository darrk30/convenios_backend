namespace BL.Exceptions
{
    public class EntidadBuscadaNoExisteException : Exception
    {
        public EntidadBuscadaNoExisteException(string entidad) : base($"No existe el/la {entidad} seleccionado(a)")
        {
        }
    }
}
