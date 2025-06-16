using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace wsConvenios.Entitys
{
    [Table("VW_REPORTE_DETALLADO")]
    public class VwReporteDetalladoEntity 
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        [Column("ideContraparte")]
        public int ideContraparte { get; set; }

        [Column("ideConvenio")]
        public int? ideConvenio { get; set; }

        [Column("txtInstitucion")]
        public string? txtInstitucion { get; set; }

        [Column("txtModalidadConvenio")]
        public string? txtModalidadConvenio { get; set; }

        [Column("txtPais")]
        public string? txtPais { get; set; }

        [Column("txtTipoInstitucion")]
        public string? txtTipoInstitucion { get; set; }

        [Column("txtSectorInstitucion")]
        public string? txtSectorInstitucion { get; set; }

        [Column("txtAnio")]
        public int? txtAnio { get; set; }

        [Column("fecSuscripcion")]
        public string? fecSuscripcion { get; set; } // formato 'dd/MM/yyyy'

        [Column("fecInicio")]
        public string? fecInicio { get; set; }

        [Column("fecFinalizacion")]
        public string? fecFinalizacion { get; set; }

        [Column("bitRenovacion")]
        public bool? bitRenovacion { get; set; }

        [Column("numPeriodoRenovacionMeses")]
        public int? numPeriodoRenovacionMeses { get; set; }

        [Column("fecFinRenovacion")]
        public string? fecFinRenovacion { get; set; }

        [Column("txtEstadoConvenio")]
        public string? txtEstadoConvenio { get; set; }

        [Column("txtObjetivoConvenio")]
        public string? txtObjetivoConvenio { get; set; }

        [Column("txtRuc")]
        public string? txtRuc { get; set; }

        [Column("txtOficina")]
        public string? txtOficina { get; set; }

        [Column("txtNombresTitular")]
        public string? txtNombresTitular { get; set; }

        [Column("txtApellidosTitular")]
        public string? txtApellidosTitular { get; set; }

        [Column("txtNombresAlterno")]
        public string? txtNombresAlterno { get; set; }

        [Column("txtApellidosAlterno")]
        public string? txtApellidosAlterno { get; set; }

        [Column("txtTipoCoordinador")]
        public string? txtTipoCoordinador { get; set; }

        [Column("txtNombres")]
        public string? txtNombres { get; set; }

        [Column("txtCargo")]
        public string? txtCargo { get; set; }

        [Column("txtCorreoElectronico")]
        public string? txtCorreoElectronico { get; set; }

        [Column("txtAdenda")]
        public string? txtAdenda { get; set; }

        [Column("fecAdenda")]
        public string? fecAdenda { get; set; }

        [Column("numAporteTotalSubvencion")]
        public string? numAporteTotalSubvencion { get; set; }

        [Column("numAporteMonetarioItp")]
        public decimal? numAporteMonetarioItp { get; set; }

        [Column("numAporteNoMonetarioItp")]
        public decimal? numAporteNoMonetarioItp { get; set; }

        [Column("numAporteTotalItp")]
        public decimal? numAporteTotalItp { get; set; }

        [Column("numAporteMonetarioSocio")]
        public decimal? numAporteMonetarioSocio { get; set; }

        [Column("numAporteNoMonetarioSocio")]
        public decimal? numAporteNoMonetarioSocio { get; set; }

        [Column("numAporteTotalSocio")]
        public decimal? numAporteTotalSocio { get; set; }

        [Column("numTotal")]
        public string? numTotal { get; set; }

        [Column("txtObservacion")]
        public string? txtObservacion { get; set; }
        
    }
}
