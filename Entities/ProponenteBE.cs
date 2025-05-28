using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("proponente", Schema = "dbo")]
    public class ProponenteBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideProponente")]
        public int id { get; set; }
        [Column("ideOficina")]
        public int oficinaId { get; set; }
        [Column("ideAcuerdo")]
        public int acuerdoId { get; set; }
    }
}
