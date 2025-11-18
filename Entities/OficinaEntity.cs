using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("VW_DATOS_COMUNES_OFICINA")]
    public class OficinaEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideOficina")]
        public int ideOficina { get; set; }
        [Column("txtCodigoOficina")]
        public string? txtCodigoOficina { get; set; }        
        [Column("txtOficina")]
        public string? txtOficina { get; set; }        
    }
}
