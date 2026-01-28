
namespace wsConvenios.Models
{
    public class ConvenioRequest
    {
        public int ideConvenio { get; set; }
        public int? ideModalidadConvenio { get; set; }
        public virtual ModalidadConvenioRequest? modalidadConvenio { get; set; }
        public int? ideTipoConvenio { get; set; }
        public virtual TipoConvenioRequest? tipoConvenio { get; set; }
        public int? ideEstadoConvenio { get; set; }
        public virtual EstadoConvenioRequest? estadoConvenio { get; set; }
        public string? txtConvenio { get; set; }
        public string? txtObjetivoConvenio { get; set; }
        public DateTime? fecSuscripcion { get; set; }
        public DateTime? fecInicio { get; set; }
        public DateTime? fecFinalizacion { get; set; }
        public bool? bitPlanTrabajo { get; set; }
        public bool? bitRenovacion { get; set; }
        public DateTime? fecInicioRenovacion { get; set; }
        public DateTime? fecFinRenovacion { get; set; }
        public string? txtObservacion { get; set; }
        // public int? ideOficinaProponente { get; set; }
        // public decimal? numAporteMonetario { get; set; }
        // public decimal? numAporteNoMonetario { get; set; }
        public decimal? numCostoTotalMonetario { get; set; }
        // public int? ideOrganoEjecutor { get; set; }
        // public virtual OficinaResponse? organoEjecutor { get; set; }
        // public int? ideCoordinadorTitular { get; set; }
        // public int? ideCoordinadorAlterno { get; set; }
        public string? txtObjetivoGeneralPlanTrabajo { get; set; }
        public DateTime? fecCulminacionPlanTrabajo { get; set; }
        public string? txtArchivoBaseLegal { get; set; }
        public string? txtArchivoBaseLegalRuta { get; set; }
        public IFormFile? archivo { get; set; }
        public Guid? uuid { get; set; }
        public int? ideEtapaEnGestion { get; set; }
        public int? ideActividadEnGestion { get; set; }
        public int? ideResponsableOPPM { get; set; }
        public virtual ICollection<ContraparteRequest>? contrapartes { get; set; }
        public virtual ICollection<OficinaProponenteRequest>? oficinasProponentes { get; set; }
        public virtual ICollection<ArchivoRequest>? archivos { get; set; }
    }

}