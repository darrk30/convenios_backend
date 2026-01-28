using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Entities
{
    [PrimaryKey(nameof(ideEtapaEnGestion), nameof(ideActividadEnGestion))]
    [Table("TG_ETAPA_EN_GESTION_VS_TG_ACTIVIDAD_EN_GESTION")]
    public class EtapaEnGestionVsActividadEnGestionEntity
    {
        [Column("ideEtapaEnGestion")]
        public int ideEtapaEnGestion { get; set; }
        [ForeignKey("ideEtapaEnGestion")]
        public EtapaEnGestionEntity etapaEnGestion { get; set; }
        [Column("ideActividadEnGestion")]
        public int ideActividadEnGestion { get; set; }
        [ForeignKey("ideActividadEnGestion")]
        public ActividadEnGestionEntity actividadEnGestion { get; set; }
        [Column("ideEstado")]
        public required int ideEstado { get; set; }
    }
}
