using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_SECTOR_INSTITUCION")]
    public class SectorInstitucionEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideSectorInstitucion")]
        public int ideSectorInstitucion { get; set; }
        [Column("txtSectorInstitucion")]
        public string? txtSectorInstitucion { get; set; }        
    }
}
