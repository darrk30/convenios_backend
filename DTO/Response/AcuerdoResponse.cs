namespace DTO.Response
{
    public class AcuerdoResponse
    {
        public int id { get; set; }
        public int? modalidadConvenioId { get; set; }
        public required string nombre { get; set; }
        public DateTime fechaSubscripcion { get; set; }
        public DateTime fechaInicio { get; set; }
        public bool renovacionAutomatica { get; set; }
        public int vigenciaMeses { get; set; }
        public int estadoAcuerdoId { get; set; }
        public int? ejecutorItpId { get; set; }
        public bool requierePlanTrabajo { get; set; }
        public DateTime fechaFin { get; set; }
        public DateTime? fechaInicioRenovacion { get; set; }
        public DateTime? fechaFinRenovacion { get; set; }
        public string? observacion { get; set; }
        public string? objetivos { get; set; }

        public required List<ContraparteComboResponse> contrapartes { get; set; }
    }
}
