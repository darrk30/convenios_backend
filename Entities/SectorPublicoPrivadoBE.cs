using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("sector_publico_privado", Schema = "dbo")]
    public class SectorPublicoPrivadoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("sector_publico_privado_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
    }
}
