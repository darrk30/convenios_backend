using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace wsConvenios.Entities
{
    [Table("TMD_NOTIFICACION")]
    public class NotificacionEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideNotificacion")]
        public int ideNotificacion { get; set; }
        [Column("ideConvenio")]
        public int ideConvenio { get; set; }
        [ForeignKey("ideConvenio")]
        public virtual ConvenioEntity convenio { get; set; }
        [Column("ideTipoNotificacion")]
        public int ideTipoNotificacion { get; set; }
        [Column("idePersona")]
        public int idePersona { get; set; }
        [ForeignKey("idePersona")]
        public virtual PersonaEntity personaANotificar { get; set; }
        [Column("bitEnviado")]
        public bool fueEnviado { get; set; }
        [Column("fecRealizado")]
        public DateTime? fecRealizado { get; set; }
        [Column("ideOficina")]
        public int ideOficina { get; set; }
        [ForeignKey("ideOficina")]
        public virtual OficinaEntity oficina { get; set; }
    }
}
