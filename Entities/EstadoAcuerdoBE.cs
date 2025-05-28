using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("estado_acuerdo", Schema = "dbo")]
    public class EstadoAcuerdoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("estado_acuerdo_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
    }
}
