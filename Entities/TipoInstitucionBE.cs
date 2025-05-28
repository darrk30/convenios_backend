using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace Entities
{
    [Table("tipo_institucion", Schema = "dbo")]
    public class TipoInstitucionBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("tipo_institucion_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
    }
}
