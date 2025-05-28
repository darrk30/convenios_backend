using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace Entities
{
    [Table("coordinador_externo", Schema = "dbo")]
    public class CoordinadorExternoBE: BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ide_coordinador_externo")]
        public int id { get; set; }
        [Column("ide_integrante_X_acuerdo")]
        public int integrante_X_acuerdoId { get; set; }
        [Column("txt_coordinador_Externo")]
        public string? nombre { get; set; }
        [Column("cargo")]
        public string? cargo { get; set; }
        [Column("id_tipo_coordinador_externo")]
        public int tipoCoordinadorExternoId { get; set; }
        [Column("correo")]
        public string? correo { get; set; }
    }
}
