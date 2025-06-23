namespace wsConvenios.Models
{
	public class InstitucionResponse
	{
		public int ideInstitucion { get; set; }
		public int? idePais { get; set; }
		public virtual PaisResponse? pais { get; set; }
		public string? txtCodigoInstitucion { get; set; }
		public string? txtInstitucion { get; set; }
		public int? ideTipoInstitucion { get; set; }
		public virtual TipoInstitucionResponse? tipoInstitucion { get; set; }
		public int? ideSectorInstitucion { get; set; }
		public virtual SectorInstitucionResponse? sectorInstitucion { get; set; }  
		public string? numIdentificadorFiscal { get; set; }  
	}
} 
