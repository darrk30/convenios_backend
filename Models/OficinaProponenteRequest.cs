
namespace wsConvenios.Models
{
    public class OficinaProponenteRequest
    {
        public int ideOficinaProponente { get; set; }
		public int? ideConvenio { get; set; }
		public int? ideOficina { get; set; }
        public virtual OficinaRequest? organoEjecutor { get; set; }
		public int? ideCoordinadorTitular { get; set; }
        public virtual PersonaRequest? personaTitular { get; set; }
		public int? ideCoordinadorAlterno { get; set; }
        public virtual PersonaRequest? personaAlterno { get; set; }
        public decimal? numAporteMonetario { get; set; }
        public decimal? numAporteNoMonetario { get; set; }
    }

}