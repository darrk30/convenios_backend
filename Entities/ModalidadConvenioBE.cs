using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Entities
{
    [Table("modalidad_convenio", Schema = "dbo")]
    public class ModalidadConvenioBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("modalidad_convenio_id")]
        public int id { get; set; }
        [Column("nombre")]
        public required string nombre { get; set; }
    }
}
