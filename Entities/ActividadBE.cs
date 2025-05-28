using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("actividad", Schema = "dbo")]
    public class ActividadBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("actividad_id")]
        public int id { get; set; }
        [Column("descripcion")]
        public string? descripcion { get; set; }
        [Column("posicion")]
        public int posicion { get; set; }
        [Column("responsable_id")]
        public int responsableId { get; set; }
        [Column("costo")]
        public decimal costo { get; set; }
        [Column("resultado_id")]
        public int resultadoId { get; set; }
    }
}
