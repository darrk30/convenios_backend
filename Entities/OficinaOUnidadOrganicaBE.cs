using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("oficina_unidad_organica", Schema = "dbo")]
    public class OficinaOUnidadOrganicaBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("oficina_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
        [Column("siglas")]
        public required string siglas { get; set; }
    }
}
