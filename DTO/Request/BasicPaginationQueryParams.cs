namespace DTO.Request
{
    /// <summary> 
    /// Parámetros para paginación de modalidad de Convenios
    /// </summary>
    public class BasicPaginationQueryParams
    {
        /// <summary> 
        /// Número de página, inicia en 1 para adelante. 
        /// Opcional, con valor por defecto interno de 1.
        /// </summary>
        public int? page { get; set; }
        /// <summary> 
        /// Tamaño de página, inicia en 1 para adelante. Opcional, con valor por defecto interno el total de recursos 
        /// </summary>
        public int? limit { get; set; }
    }
}
