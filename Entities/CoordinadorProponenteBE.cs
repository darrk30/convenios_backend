using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("coordinador_proponente", Schema = "dbo")]
    public class CoordinadorProponenteBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ide_coordinador_proponente")]
        public int id { get; set; }
        [Column("idePersona")]
        public int personaId { get; set; }
        [Column("tipo_coordinador")]
        public required string tipoCoordinador { get; set; }
        [Column("ide_proponente")]
        public int proponenteId { get; set; }
    }
}
