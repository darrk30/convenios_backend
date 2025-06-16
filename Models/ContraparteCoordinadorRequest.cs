namespace wsConvenios.Models
{
	public class ContraparteCoordinadorRequest
	{
		public int ideContraparteCoordinador { get; set; }
		public int? ideContraparte { get; set; }
		public virtual ContraparteRequest? contraparte { get; set; }
		public int? ideConvenio { get; set; }
		public int? ideTipoCoordinador { get; set; }
		public virtual TipoCoordinadorRequest? tipoCoordinador { get; set; }
		public string? txtNombres { get; set; }
		public string? txtCargo { get; set; }
		public string? txtCorreoElectronico { get; set; }   
	}
} 
