namespace DTO.Response
{
    public class InstitucionResponse
    {
        public int id { get; set; }
        public required string nombre { get; set; }
        public string? pais { get; set; }
        public string? tipoInstitucion { get; set; }
        public string? sectorPublicPrivado { get; set; }
        public string? telefono { get; set; }
        public string? correo { get; set; }
        public string? domicilioFiscal { get; set; }

    }
}
