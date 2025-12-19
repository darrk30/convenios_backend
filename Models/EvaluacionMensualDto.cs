using wsConvenios.Entities;

namespace wsConvenios.Models
{
    public class EvaluacionMensualDto
    {
        public string Mes { get; set; } = default!;
        public string NombreMes { get; set; } = default!;
        public int? IdeEvaluacionAnual { get; set; }
        public bool TieneRegistro { get; set; }
        //public EvaluacionAnualEntity? Evaluacion { get; set; }

        public EvaluacionMensualDetalleDto? Evaluacion { get; set; }

    }
}
