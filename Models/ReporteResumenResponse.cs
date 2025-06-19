namespace wsConvenios.Models
{
	public class ReporteResumenResponse
	{
		public int ideContraparte { get; set; }
        public int? ideConvenio { get; set; }
        public string? txtInstitucion { get; set; }
        public string? txtPais { get; set; }
        public string? txtTipoConvenio { get; set; }
        public string? txtModalidadConvenio { get; set; }
        public string? txtConvenio { get; set; }
        public string? txtObjetivoConvenio { get; set; }
        public decimal? numAporteMonetario { get; set; }
        public string? fecInicio { get; set; }
        public string? fecFinalizacion { get; set; }
        public string? txtOficina { get; set; }  
	}
} 
