
namespace wsConvenios.Models
{
    public class EvaluacionAnualPlanTrabajoRequest
    {
        public int ideEvaluacionAnualPlanTrabajo { get; set; }
        public int? ideConvenio { get; set; }
        public virtual ConvenioRequest? convenio { get; set; }
        public string? txtInformacionPlanTrabajo { get; set; }
        public DateTime? fecEvaluacion { get; set; }
        public string? txtArchivoEvidencia { get; set; }
        public string? txtArchivoEvidenciaRuta { get; set; }
        public Guid? uuid { get; set; }
        public IFormFile? archivo { get; set; }
    }

}