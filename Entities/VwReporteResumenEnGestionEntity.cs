using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("VW_REPORTE_RESUMEN_EN_GESTION")]
    public class VwReporteResumenEnGestionEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideContraparte")]
        public long ideContraparte { get; set; }
        [Column("ideConvenio")]
        public int? ideConvenio { get; set; }
        [Column("txtInstitucion")]
        public string? txtInstitucion { get; set; }
        [Column("txtTipoConvenio")]
        public string? txtTipoConvenio { get; set; }
        [Column("txtConvenio")]
        public string? txtConvenio { get; set; }
        [Column("txtObjetivoConvenio")]
        public string? txtObjetivoConvenio { get; set; }
        [Column("txtOrganoProponente")]
        public string? txtOrganoProponente { get; set; }
        [Column("txtExpediente")]
        public string? txtExpediente { get; set; }
        [Column("txtTipoDocumento")]
        public string? txtTipoDocumento { get; set; }
        [Column("txtNumeroDocumento")]
        public string? txtNumeroDocumento { get; set; }
        [Column("fecEmision")]
        public string? fecEmision { get; set; }
        [Column("fecEmisionDatetime")]
        public DateTime? fecEmisionDatetime { get; set; }            
        [Column("txtDependencia")]
        public string? txtDependencia { get; set; }
        [Column("txtEtapaEnGestion")]
        public string? txtEtapaEnGestion { get; set; }
        [Column("txtActividadEnGestion")]
        public string? txtActividadEnGestion { get; set; }
        [Column("ideResponsableOPPM")]
        public int? ideResponsableOPPM { get; set; }
    }
}
