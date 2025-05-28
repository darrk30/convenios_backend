namespace DTO.Request
{
    public class AcuerdoRequest
    {
        public required string nombre { get; set; }
        public int? modalidadConvenioId { get; set; }
        public string? nuevoNombreModalidadConvenio { get; set; }
        public string? objetivos { get; set; }
        public DateTime fechaSubscripcion { get; set; }
        public DateTime fechaInicio { get; set; }
        public int vigenciaMeses { get; set; }
        public int? estadoAcuerdoId { get; set; }
        public bool requierePlanTrabajo { get; set; }
        public bool renovacionAutomatica { get; set; }
        public DateTime? fechaInicioRenovacion { get; set; }
        public DateTime? fechaFinRenovacion { get; set; }
        public string? observacion { get; set; }

    }
}
