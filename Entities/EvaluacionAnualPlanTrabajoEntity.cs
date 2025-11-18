using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
	[Table("TMD_EVALUACION_ANUAL_PLAN_TRABAJO")]
	public class EvaluacionAnualPlanTrabajoEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("ideEvaluacionAnualPlanTrabajo")]
		public int ideEvaluacionAnualPlanTrabajo { get; set; }
		[Column("ideConvenio")]
		public int? ideConvenio { get; set; }
		[ForeignKey("ideConvenio")]
        public virtual ConvenioEntity? convenio { get; set; }
		[Column("txtInformacionPlanTrabajo")]
		public string? txtInformacionPlanTrabajo { get; set; }
		[Column("fecEvaluacion")]
		public DateTime? fecEvaluacion { get; set; }
		[Column("txtArchivoEvidencia")]
		[StringLength(255)]
		public string? txtArchivoEvidencia { get; set; }

		[Column("txtArchivoEvidenciaRuta")]
		[StringLength(255)]
		public string? txtArchivoEvidenciaRuta { get; set; }
		
		[Column("uuid")]
        public Guid? uuid { get; set; }
	}
}
