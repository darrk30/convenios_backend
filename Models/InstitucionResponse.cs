namespace wsConvenios.Models
{
	public class InstitucionResponse
	{
		public int ideInstitucion { get; set; }
		public int? idePais { get; set; }
		public virtual PaisResponse? pais { get; set; }
		public string? txtCodigoInstitucion { get; set; }
		public string? txtInstitucion { get; set; }
	}
} 
