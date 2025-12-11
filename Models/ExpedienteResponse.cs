namespace wsConvenios.Models
{
	public class ExpedienteResponse
	{
		public int ideExpediente { get; set; }
        public int ideConvenio { get; set; }
        public string? txtExpediente { get; set; } 
        public string? txtTipoDocumento { get; set; }
        public string? txtNumeroDocumento { get; set; } 
        public DateTime? fecEmision { get; set; } 
        public string? txtAsunto { get; set; }
        public string? txtDependencia { get; set; }
	}
} 
