using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entities
{
    [Table("TG_PAIS")]
    public class PaisEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("idePais")]
        public int idePais { get; set; }
        [Column("txtPais")]
        public string? txtPais { get; set; }        
    }
}
