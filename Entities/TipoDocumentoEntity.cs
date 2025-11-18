using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
  [Table("TG_TIPO_DOCUMENTO")]
  public class TipoDocumentoEntity : BaseEntity
  {
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    [Column("ideTipoDocumento")]
    public int ideTipoDocumento { get; set; }
    [Column("txtCodigoTipoDocumento")]
    public string? txtCodigoTipoDocumento { get; set; }
    [Column("txtTipoDocumento")]
    public string? txtTipoDocumento { get; set; }             
    }
}
