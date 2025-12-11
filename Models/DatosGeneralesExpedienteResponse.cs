namespace wsConvenios.Models
{
    public class DatosGeneralesExpedienteResponse
    {
        public string nroExpedienteInicial { get; set; }
        public string tipoDocumentoInicial { get; set; }
        public string nroDocumentoInicial { get; set; }
        public string areaInicial { get; set; }
        public string fechaEmisionInicial { get; set; }
        public int tiempoTranscurridoInicial { get; set; }
        public string nroExpedienteActual { get; set; }
        public string tipoDocumentoActual { get; set; }
        public string nroDocumentoActual { get; set; }
        public string areaActual { get; set; }
        public string fechaEmisionActual { get; set; }
        public int tiempoTranscurridoActual { get; set; }
    }
}
