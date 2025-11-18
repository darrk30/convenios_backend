using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace wsConvenios.Entities
{
    [Table("TMD_CONTRAPARTE")]
    public class ContraparteEntity : BaseEntity
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideContraparte")]
        public int ideContraparte { get; set; }
        [Column("ideConvenio")]

        
        public int? ideConvenio { get; set; }
        [JsonIgnore]
        [ForeignKey("ideConvenio")]
        public virtual ConvenioEntity? convenio { get; set; }
         [Column("ideInstitucion")]
        public int? ideInstitucion { get; set; }
        [ForeignKey("ideInstitucion")]
        public virtual InstitucionEntity? institucion { get; set; }
         [Column("numAporteMonetario")]
        public decimal? numAporteMonetario { get; set; }
         [Column("numAporteNoMonetario")]
        public decimal? numAporteNoMonetario { get; set; }
        public virtual ICollection<ContraparteCoordinadorEntity>? coordinadores { get; set; }
    }
}
