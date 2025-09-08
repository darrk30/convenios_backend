namespace wsConvenios.Models
{
    public class ReportingQuery
    {
        public int? ideEstadoConvenio { get; set; }
        public List<int>? ideTipoConvenio { get; set; }
        public List<int>? ideAnio { get; set; }
        public List<int>? idePais { get; set; }
        public List<int>? ideContraparte { get; set; }
        public List<int>? ideOrganoEjecutor { get; set; }
        public string? txtBusquedaGeneral { get; set; }
    }
}
