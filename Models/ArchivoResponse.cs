namespace wsConvenios.Models
{
	public class ArchivoResponse
	{
		public int ideArchivo { get; set; }
		public int? ideConvenio { get; set; }
		//public virtual ConvenioResponse? convenio { get; set; }
		public int? ideTipoDocumento { get; set; }
		public virtual TipoDocumentoResponse? tipoDocumento { get; set; }
		public string? txtArchivo { get; set; }
		public string? txtArchivoRuta { get; set; }
		public string? txtTipoDocumentoOtro { get; set; }
		public IFormFile? archivo { get; set; }
		public Guid? uuid { get; set; }
	}
} 
