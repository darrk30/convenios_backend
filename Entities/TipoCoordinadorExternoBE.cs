using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("tipo_coordinador_externo", Schema = "dbo")]
    public class TipoCoordinadorExternoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ide_tipo_coordinador_externo")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
    }
}
