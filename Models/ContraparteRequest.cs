namespace wsConvenios.Models
{
	public class ContraparteRequest
	{
		public int ideContraparte { get; set; }
		public int? ideConvenio { get; set; }
		public virtual ConvenioRequest? convenio { get; set; }
		public int? ideInstitucion { get; set; }
		public virtual InstitucionRequest? institucion { get; set; }
		public decimal? numAporteMonetario { get; set; }
		public decimal? numAporteNoMonetario { get; set; }   
	}
} 
