using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_TIPO_COORDINADOR")]
    public class TipoCoordinadorEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideTipoCoordinador")]
        public int ideTipoCoordinador { get; set; }
        [Column("txtCodigoTipoCoordinador")]
        public string? txtCodigoTipoCoordinador { get; set; }        
        [Column("txtTipoCoordinador")]
        public string? txtTipoCoordinador { get; set; }        
    }
}
