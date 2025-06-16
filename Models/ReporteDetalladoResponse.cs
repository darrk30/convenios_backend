namespace wsConvenios.Models
{
	public class ReporteDetalladoResponse
	{
		public int ideContraparte { get; set; }
        public int? ideConvenio { get; set; }
        public string? txtInstitucion { get; set; }
        public string? txtModalidadConvenio { get; set; }
        public string? txtPais { get; set; }
        public string? txtTipoInstitucion { get; set; }
        public string? txtSectorInstitucion { get; set; }
        public int? txtAnio { get; set; }
        public string? fecSuscripcion { get; set; } 
        public string? fecInicio { get; set; }
        public string? fecFinalizacion { get; set; }
        public bool? bitRenovacion { get; set; }
        public int? numPeriodoRenovacionMeses { get; set; }
        public string? fecFinRenovacion { get; set; }
        public string? txtEstadoConvenio { get; set; }
        public string? txtObjetivoConvenio { get; set; }
        public string? txtRuc { get; set; }
        public string? txtOficina { get; set; }
        public string? txtNombresTitular { get; set; }
        public string? txtApellidosTitular { get; set; }
        public string? txtNombresAlterno { get; set; }
        public string? txtApellidosAlterno { get; set; }
        public string? txtTipoCoordinador { get; set; }
        public string? txtNombres { get; set; }
        public string? txtCargo { get; set; }
        public string? txtCorreoElectronico { get; set; }
        public string? txtAdenda { get; set; }
        public string? fecAdenda { get; set; }
        public string? numAporteTotalSubvencion { get; set; }
        public decimal? numAporteMonetarioItp { get; set; }
        public decimal? numAporteNoMonetarioItp { get; set; }
        public decimal? numAporteTotalItp { get; set; }
        public decimal? numAporteMonetarioSocio { get; set; }
        public decimal? numAporteNoMonetarioSocio { get; set; }
        public decimal? numAporteTotalSocio { get; set; }
        public string? numTotal { get; set; }
        public string? txtObservacion { get; set; }
	}
} 
