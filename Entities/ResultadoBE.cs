using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("resultado", Schema = "dbo")]
    public class ResultadoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("resultado_id")]
        public int id { get; set; }
        [Column("posicion")]
        public int posicion { get; set; }
        [Column("acuerdo_id")]
        public int acuerdoId { get; set; }
    }
}
