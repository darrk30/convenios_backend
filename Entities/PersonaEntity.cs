using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
	[Table("VW_DATOS_COMUNES_PERSONA")]
	public class PersonaEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("idePersona")]
		public int idePersona { get; set; }
		[Column("txtNombres")]
		public string? txtNombres { get; set; }
		[Column("txtApellidos")]
		public string? txtApellidos { get; set; }
		[Column("ideOficina")]
		public int? ideOficina { get; set; }
        [Column("txtEmailItp")]
        public string? txtEmailItp { get; set; }
    }
}
