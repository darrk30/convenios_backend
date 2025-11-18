using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_TIPO_INSTITUCION")]
    public class TipoInstitucionEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideTipoInstitucion")]
        public int ideTipoInstitucion { get; set; }
        [Column("txtTipoInstitucion")]
        public string? txtTipoInstitucion { get; set; }        
    }
}
