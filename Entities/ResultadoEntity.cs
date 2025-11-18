using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
  	[Table("TMD_RESULTADO")]
	public class ResultadoEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("ideResultado")]
		public int ideResultado { get; set; }
		[Column("ideConvenio")]
		public int? ideConvenio { get; set; }
		[Column("txtResultado")]
		public string? txtResultado { get; set; }
		[Column("txtDescripcion")]
		public string? txtDescripcion { get; set; }                   
	}
}
