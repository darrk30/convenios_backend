using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("acitividad_X_mes", Schema = "dbo")]
    public class Actividad_X_MesBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("actividad_X_mes_id")]
        public int id { get; set; }
        [Column("actividad_id")]
        public int actividadId { get; set; }
        [Column("mes")]
        public int mes { get; set; }
    }
}
