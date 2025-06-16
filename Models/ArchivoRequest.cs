namespace wsConvenios.Models
{
	public class ArchivoRequest
	{
		public int ideArchivo { get; set; }
		public int? ideConvenio { get; set; }
		public virtual ConvenioRequest? convenio { get; set; }
		public int? ideTipoDocumento { get; set; }
		public string? txtArchivo { get; set; }
		public string? txtArchivoRuta { get; set; }
		public string? txtTipoDocumentoOtro { get; set; }
		public IFormFile? archivo { get; set; }
		public Guid? uuid { get; set; }
	}
} 
