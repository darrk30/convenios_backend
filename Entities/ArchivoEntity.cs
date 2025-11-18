using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace wsConvenios.Entities
{
	[Table("TMD_ARCHIVO")]
	public class ArchivoEntity : BaseEntity
	{
		[Key]
		[DatabaseGenerated(DatabaseGeneratedOption.Identity)]
		[Column("ideArchivo")]
		public int ideArchivo { get; set; }
		[Column("ideConvenio")]
		public int? ideConvenio { get; set; }
		[JsonIgnore]
		[ForeignKey("ideConvenio")]
        public virtual ConvenioEntity? convenio { get; set; }
		[Column("ideTipoDocumento")]
		public int? ideTipoDocumento { get; set; }
		[ForeignKey("ideTipoDocumento")]
        public virtual TipoDocumentoEntity? tipoDocumento { get; set; }
		[Column("txtArchivo")]
		public string? txtArchivo { get; set; }
		[Column("txtArchivoRuta")]
		public string? txtArchivoRuta { get; set; }
		[Column("txtTipoDocumentoOtro")]
		public string? txtTipoDocumentoOtro { get; set; }
		[Column("uuid")]
        public Guid? uuid { get; set; }
	}
}
