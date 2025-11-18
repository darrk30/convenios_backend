using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace wsConvenios.Entities
{
	[Table("TMD_OFICINA_PROPONENTE")]
	public class OficinaProponenteEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("ideOficinaProponente")]
		public int ideOficinaProponente { get; set; }
		[Column("ideConvenio")]
		public int? ideConvenio { get; set; }
		[JsonIgnore]
		[ForeignKey("ideConvenio")]
        public virtual ConvenioEntity? convenio { get; set; }
		[Column("ideOficina")]
		public int? ideOficina { get; set; }
		[ForeignKey("ideOficina")]
        public virtual OficinaEntity? organoEjecutor { get; set; }
		[Column("ideCoordinadorTitular")]
		public int? ideCoordinadorTitular { get; set; }
		[ForeignKey("ideCoordinadorTitular")]
        public virtual PersonaEntity? personaTitular { get; set; }
		[Column("ideCoordinadorAlterno")]
		public int? ideCoordinadorAlterno { get; set; }
		[ForeignKey("ideCoordinadorAlterno")]
        public virtual PersonaEntity? personaAlterno { get; set; }
		[Column("numAporteMonetario", TypeName = "decimal(18,2)")]
        public decimal? numAporteMonetario { get; set; }

        [Column("numAporteNoMonetario", TypeName = "decimal(18,2)")]
        public decimal? numAporteNoMonetario { get; set; }

	}
}
