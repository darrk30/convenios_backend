namespace wsConvenios.Models
{
    public class ReporteResumenEnGestionResponse
    {
        public int ideContraparte { get; set; }
        public int? ideConvenio { get; set; }
        public string? txtInstitucion { get; set; }
        public string? txtTipoConvenio { get; set; }
        public string? txtConvenio { get; set; }
        public string? txtObjetivoConvenio { get; set; }
        public string? txtOrganoProponente { get; set; }
        public string? txtExpediente { get; set; }
        public string? txtTipoDocumento { get; set; }
        public string? txtNumeroDocumento { get; set; }
        public string? fecEmision { get; set; }
        public DateTime? fecEmisionDatetime { get; set; }
        public string? txtDependencia { get; set; }
        public string? txtEtapaEnGestion { get; set; }
        public string? txtActividadEnGestion { get; set; }
        public int? ideResponsableOPPM { get; set; }
    }
}
