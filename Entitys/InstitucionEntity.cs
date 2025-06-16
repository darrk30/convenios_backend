using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace wsConvenios.Entitys
{
    [Table("TG_INSTITUCION")]
    public class InstitucionEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideInstitucion")]
        public int ideInstitucion { get; set; }
        [Column("idePais")]
        public int? idePais { get; set; }
        [ForeignKey("idePais")]
		public virtual PaisEntity? pais { get; set; }
        [Column("txtCodigoInstitucion")]
        public string? txtCodigoInstitucion { get; set; }        
        [Column("txtInstitucion")]
        public string? txtInstitucion { get; set; }        
    }
}
