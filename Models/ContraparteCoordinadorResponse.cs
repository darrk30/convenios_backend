namespace wsConvenios.Models
{
	public class ContraparteCoordinadorResponse
	{
		public int ideContraparteCoordinador { get; set; }
		public int? ideContraparte { get; set; }
		public virtual ContraparteResponse? contraparte { get; set; }
		public int? ideConvenio { get; set; }
		public int? ideTipoCoordinador { get; set; }
		public virtual TipoCoordinadorResponse? tipoCoordinador { get; set; }
		public string? txtNombres { get; set; }
		public string? txtCargo { get; set; }
		public string? txtCorreoElectronico { get; set; } 
	}
} 
