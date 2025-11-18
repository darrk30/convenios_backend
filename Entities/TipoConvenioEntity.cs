using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_TIPO_CONVENIO")]
    public class TipoConvenioEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideTipoConvenio")]
        public int ideTipoConvenio { get; set; }
        [Column("txtCodigoTipoConvenio")]
        public string? txtCodigoTipoConvenio { get; set; }        
        [Column("txtTipoConvenio")]
        public string? txtTipoConvenio { get; set; }        
    }
}
