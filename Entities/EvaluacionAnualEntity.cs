using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
	[Table("TMD_EVALUACION_ANUAL")]
	public class EvaluacionAnualEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("ideEvaluacionAnual")]
		public int ideEvaluacionAnual { get; set; }
		[Column("ideConvenio")]
		public int? ideConvenio { get; set; }
		[ForeignKey("ideConvenio")]
        public virtual ConvenioEntity? convenio { get; set; }
		[Column("txtActividadEjecutada")]
		public string? txtActividadEjecutada { get; set; }
		[Column("txtActividadProgramada")]
		public string? txtActividadProgramada { get; set; }
		[Column("txtProblemaPresentado")]
		public string? txtProblemaPresentado { get; set; }
		[Column("txtPrincipalLogro")]
		public string? txtPrincipalLogro { get; set; }
		[Column("txtLeccionAprendida")]
		public string? txtLeccionAprendida { get; set; }
		[Column("bitExtension")]
		public bool? bitExtension { get; set; }
		[Column("fecEvaluacion")]
		public DateTime? fecEvaluacion { get; set; }
		[Column("txtActividadEspecifica")]
		public string? txtActividadEspecifica { get; set; }
	}
}
