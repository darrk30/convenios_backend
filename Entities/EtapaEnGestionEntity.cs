using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_ETAPA_EN_GESTION")]
    public class EtapaEnGestionEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideEtapaEnGestion")]
        public int ideEtapaEnGestion { get; set; }
        [Column("txtEtapaEnGestion")]
        public required string txtEtapaEnGestion { get; set; }
        [Column("numOrden")]
        public required int orden { get; set; }
        [Column("ideEstado")]
        public required int ideEstado { get; set; }
    }
}
