
namespace wsConvenios.Models
{
	public class InstitucionRequest
	{
		public int ideInstitucion { get; set; }
		public int? idePais { get; set; }
		public virtual PaisRequest? pais { get; set; }
		public string? txtCodigoInstitucion { get; set; }
		public string? txtInstitucion { get; set; }
		public int? ideTipoInstitucion { get; set; }
		public virtual TipoInstitucionRequest? tipoInstitucion { get; set; }
		public int? ideSectorInstitucion { get; set; }
		public virtual SectorInstitucionRequest? sectorInstitucion { get; set; }  
		public string? numIdentificadorFiscal { get; set; }  
	}
} 