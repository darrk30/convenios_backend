using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("tipo_integrante", Schema = "dbo")]
    public class TipoIntegranteBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("tipo_integrante_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
    }
}
