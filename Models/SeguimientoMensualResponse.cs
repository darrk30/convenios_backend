using wsConvenios.Entities;

namespace wsConvenios.Models
{
    public class SeguimientoMensualResponse
    {
        public int? ideConvenio { get; set; }
        public ConvenioResponse? convenio { get; set; }

        public List<EvaluacionMensualDto> periodos { get; set; } = new();
    }
}
