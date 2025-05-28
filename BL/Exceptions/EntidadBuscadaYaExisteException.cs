namespace BL.Exceptions
{
    public class EntidadBuscadaYaExisteException : Exception
    {
        public EntidadBuscadaYaExisteException(string entidad) : base($"Ya existe el/la {entidad} seleccionado(a)")
        {
        }
    }
}
