
namespace wsConvenios.Models
{
    public class EvaluacionAnualResponse
    {
        public int ideEvaluacionAnual { get; set; }
		public int? ideConvenio { get; set; }
		public virtual ConvenioResponse? convenio { get; set; }
		public string? txtActividadEjecutada { get; set; }
		public string? txtActividadProgramada { get; set; }
		public string? txtProblemaPresentado { get; set; }
		public string? txtPrincipalLogro { get; set; }
		public string? txtLeccionAprendida { get; set; }
		public bool? bitExtension { get; set; }
		public DateTime? fecEvaluacion { get; set; }
		public string? txtActividadEspecifica { get; set; }
        public bool? bitTieneInforme { get; set; }
        public bool? bitCumpleObjetivo { get; set; }
        public string? txtComentarios { get; set; }
        public string? txtSugerencias { get; set; }
        public string? txtAnio { get; set; }
        public string? txtMes { get; set; }
        public bool? bitMensual { get; set; }
    }

}