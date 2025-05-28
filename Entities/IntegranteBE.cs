using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("integrante", Schema = "dbo")]
    public class IntegranteBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("integrante_id")]
        public int id { get; set; }
        [Column("tipo_integrante_id")]
        public int tipoIntegranteId { get; set; }
    }
}
