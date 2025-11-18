using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_MODALIDAD_CONVENIO")]
    public class ModalidadConvenioEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideModalidadConvenio")]
        public int ideModalidadConvenio { get; set; }
        [Column("txtCodigoModalidadConvenio")]
        public string? txtCodigoModalidadConvenio { get; set; }        
        [Column("txtModalidadConvenio")]
        public string? txtModalidadConvenio { get; set; }     
    }
}
