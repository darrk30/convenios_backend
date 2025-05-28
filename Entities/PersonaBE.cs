using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("persona", Schema = "dbo")]
    public class PersonaBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("persona_id")]
        public int id { get; set; }
        [Column("nombres")]
        public string nombres { get; set; }
        [Column("apellidos")]
        public string apellidos { get; set; }
        [Column("pais_id")]
        public int paisId { get; set; }
        [Column("integrante_id")]
        public int? integranteId { get; set; }
        [Column("oficina_id")]
        public int? oficinaId { get; set; }
    }
}
