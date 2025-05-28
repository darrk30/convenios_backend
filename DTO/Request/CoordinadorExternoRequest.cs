namespace DTO.Request
{
    public class CoordinadorExternoRequest
    {
        public int integranteFrontendId { get; set; }
        public string? nombre { get; set; }
        public string? cargo { get; set; }
        public int tipoCoordinadorExternoId { get; set; }
        public string? correo { get; set; }
    }
}
