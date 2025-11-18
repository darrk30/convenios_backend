using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
  [Table("TMD_CONTRAPARTE_COORDINADOR")]
	public class ContraparteCoordinadorEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("ideContraparteCoordinador")]
		public int ideContraparteCoordinador { get; set; }
		[Column("ideContraparte")]
		public int? ideContraparte { get; set; }
		[ForeignKey("ideContraparte")]
        public virtual ContraparteEntity? contraparte { get; set; }
		[Column("ideConvenio")]
		public int? ideConvenio { get; set; }
		[Column("ideTipoCoordinador")]
		public int? ideTipoCoordinador { get; set; }
		[ForeignKey("ideTipoCoordinador")]
        public virtual TipoCoordinadorEntity? tipoCoordinador { get; set; }
		[Column("txtNombres")]
		public string? txtNombres { get; set; }
		[Column("txtCargo")]
		public string? txtCargo { get; set; }
		[Column("txtCorreoElectronico")]
		public string? txtCorreoElectronico { get; set; }           
    }
}
