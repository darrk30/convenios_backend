using DTO.Request;

namespace DTO.Response
{
    public class DatosITPResponse
    {
        public int? ejecutorItpId { get; set; }
        public decimal? aporteMonetario { get; set; }
        public decimal? aporteNoMonetario { get; set; }

        public List<ProponenteResponse>? proponentes { get; set; }
    }
}
