
namespace wsConvenios.Models
{
    public class OficinaProponenteResponse
    {
        public int ideOficinaProponente { get; set; }
		public int? ideConvenio { get; set; }
		public int? ideOficina { get; set; }
        public virtual OficinaResponse? organoEjecutor { get; set; }
		public int? ideCoordinadorTitular { get; set; }
        public virtual PersonaResponse? personaTitular { get; set; }
		public int? ideCoordinadorAlterno { get; set; }
        public virtual PersonaResponse? personaAlterno { get; set; }
        public decimal? numAporteMonetario { get; set; }
        public decimal? numAporteNoMonetario { get; set; }
    }

}