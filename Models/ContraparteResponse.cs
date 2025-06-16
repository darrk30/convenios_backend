namespace wsConvenios.Models
{
	public class ContraparteResponse
	{
		public int ideContraparte { get; set; }
		public int? ideConvenio { get; set; }
		//public virtual ConvenioResponse? convenio { get; set; }
		public int? ideInstitucion { get; set; }
		public virtual InstitucionResponse? institucion { get; set; }
		public decimal? numAporteMonetario { get; set; }
		public decimal? numAporteNoMonetario { get; set; }   
	}
} 
