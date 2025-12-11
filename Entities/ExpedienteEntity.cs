using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TMD_EXPEDIENTE")]
    public class ExpedienteEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideExpediente")]
        public int ideExpediente { get; set; }
        [Column("ideConvenio")]
        public int ideConvenio { get; set; }
        [ForeignKey("ideConvenio")]
        public virtual ConvenioEntity? convenio { get; set; }
        [Column("txtExpediente")]
        public string? txtExpediente { get; set; } 
        [Column("txtTipoDocumento")]
        public string? txtTipoDocumento { get; set; }
        [Column("txtNumeroDocumento")]
        public string? txtNumeroDocumento { get; set; } 
        [Column("fecEmision")]
        public DateTime? fecEmision { get; set; } 
        [Column("txtAsunto")]
        public string? txtAsunto { get; set; }
        [Column("txtDependencia")]
        public string? txtDependencia { get; set; }
    }
}
