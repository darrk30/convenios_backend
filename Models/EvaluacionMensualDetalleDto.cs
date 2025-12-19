using wsConvenios.Entities;

namespace wsConvenios.Models
{
    public class EvaluacionMensualDetalleDto
    {
        public int ideEvaluacionAnual { get; set; }
        public string? txtMes { get; set; }
        public string? txtAnio { get; set; }

        public bool? bitCumpleObjetivo { get; set; }
        public bool? bitTieneInforme { get; set; }

        public string? txtActividadEjecutada { get; set; }
        public string? txtActividadProgramada { get; set; }
    }

    public class EvaluacionMensualQueryDto
    {
        public int ideEvaluacionAnual { get; set; }
        public int? ideConvenio { get; set; }
        public string? txtMes { get; set; }
        public string? txtAnio { get; set; }

        public bool? bitCumpleObjetivo { get; set; }
        public bool? bitTieneInforme { get; set; }

        public string? txtActividadEjecutada { get; set; }
        public string? txtActividadProgramada { get; set; }

        public ConvenioEntity? Convenio { get; set; }
    }
}
