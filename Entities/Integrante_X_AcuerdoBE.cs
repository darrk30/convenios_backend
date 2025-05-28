using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("integrante_X_acuerdo", Schema = "dbo")]
    public class Integrante_X_AcuerdoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("integrante_X_acuerdo_id")]
        public int id { get; set; }
        [Column("integrante_id")]
        public int integranteId { get; set; }
        [Column("acuerdo_id")]
        public int acuerdoId { get; set; }
    }
}
