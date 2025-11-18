using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_ESTADO_CONVENIO")]
    public class EstadoConvenioEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideEstadoConvenio")]
        public int ideEstadoConvenio { get; set; }
        [Column("txtCodigoEstadoConvenio")]
        public string? txtCodigoEstadoConvenio { get; set; }        
        [Column("txtEstadoConvenio")]
        public string? txtEstadoConvenio { get; set; }        
    }
}
