using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace wsConvenios.Entities
{
    [Table("VW_REPORTE_RESUMEN")]
    public class VwReporteResumenEntity 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideContraparte")]
        public long ideContraparte { get; set; }
        [Column("ideConvenio")]
        public int? ideConvenio { get; set; }
        [Column("txtInstitucion")]
        public string? txtInstitucion { get; set; }
        [Column("txtPais")]
        public string? txtPais { get; set; }
        [Column("txtTipoConvenio")]
        public string? txtTipoConvenio { get; set; }
        [Column("txtModalidadConvenio")]
        public string? txtModalidadConvenio { get; set; }
        [Column("txtConvenio")]
        public string? txtConvenio { get; set; }
        [Column("txtObjetivoConvenio")]
        public string? txtObjetivoConvenio { get; set; }
        [Column("numAporteMonetario")]
        public decimal? numAporteMonetario { get; set; }
        [Column("fecInicio")]
        public string? fecInicio { get; set; }
        [Column("fecFinalizacion")]
        public string? fecFinalizacion { get; set; }
        [Column("txtOficina")]
        public string? txtOficina { get; set; }
        
    }
}
