using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_ACTIVIDAD_EN_GESTION")]
    public class ActividadEnGestionEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideActividadEnGestion")]
        public int ideActividadEnGestion { get; set; }
        [Column("txtActividadEnGestion")]
        public required string txtActividadEnGestion { get; set; }
        [Column("ideEstado")]
        public required int ideEstado { get; set; }
    }
}
