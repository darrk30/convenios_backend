namespace DTO.Request
{
    /// <summary> 
    /// Parámetros para la búsqueda y paginación de convenios interinstitucionales
    /// </summary>
    public class ConveniosQueryParams: BasicPaginationQueryParams
    {
        /// <summary>
        /// id del estado de acuerdo a buscar
        /// Opcional, cuando no se manda la api devuelve convenios con cualquier estado
        /// </summary>
        public int? estadoAcuerdoId { get; set; }
        /// <summary>
        /// id de la modalidad de convenio a buscar
        /// Opcional, cuando no se manda la api devuelve convenios de cualquier modalidad
        /// </summary>
        public int? modalidadConvenioId { get; set; }
        /// <summary>
        /// id del integrante o contraparte para el que se desea listar los convenios
        /// Opcional, cuando no se manda la api devuelve convenios de cualquier contraparte
        /// </summary>
        public int? integranteId { get; set; }
        /// <summary>
        /// id del pais de la contraparte para el que se desea listar los convenios
        /// Opcional, cuando no se manda la api devuelve convenios con contrapartes de cualquier pais
        /// </summary>
        public int? paisId { get; set; }
        /// <summary>
        /// id del tipo de institucion de la contraparte para la que se desea listar los convenios
        /// Opcional, cuando no se manda la api devuelve convenios con contrapartes de cualquier tipo
        /// </summary>
        public int? tipoInstitucionId { get; set; }
        /// <summary>
        /// id del campo que define si la contraparte es publica, privada o internacional
        /// Opcional, cuando no se manda la api devuelve convenios con contrapartes de cualquier sector sea publico, privado o internacional
        /// </summary>
        public int? sectorPublicPrivadoId { get; set; }
        /// <summary>
        /// id del año a buscar
        /// Opcional, cuando no se manda la api devuelve convenios de cualquier año
        /// </summary>
        public int? year { get; set; }
    }
}
