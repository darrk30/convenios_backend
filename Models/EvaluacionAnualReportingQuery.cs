namespace wsConvenios.Models
{
    public class EvaluacionAnualReportingQuery
    {

        public int tipoReporte { get; set; }
        public int? ideEstadoConvenio { get; set; }
        public int? ideConvenio { get; set; }
        public List<int>? ideTipoConvenio { get; set; }
        public int? ideAnio { get; set; }
        public List<int>? idePais { get; set; }
        public List<int>? ideContraparte { get; set; }
        public List<int>? ideOrganoEjecutor { get; set; }
        //public string? txtBusquedaGeneral { get; set; }
    }
}
