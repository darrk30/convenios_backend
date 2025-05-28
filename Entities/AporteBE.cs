using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("actividad", Schema = "dbo")]
    public class AporteBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("aporte_id")]
        public int id { get; set; }
        [Column("aporte_monetario")]
        public decimal? aporteMonetario { get; set; }
        [Column("aporte_no_monetario")]
        public decimal? aporteNoMonetario { get; set; }
        [Column("integrante_X_acuerdo_id")]
        public int integranteXAcuerdoId { get; set; }
    }
}
