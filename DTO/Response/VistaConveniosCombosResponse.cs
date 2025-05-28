namespace DTO.Response
{
    public class VistaConveniosCombosResponse
    {
        public List<ComboResponse> estadosConvenios { get; set; }
        public List<int> years { get; set; }
        public List<ComboResponse> modalidadesConvenios { get; set; }
        public List<ComboResponse> nombresContrapartes { get; set; }
        public List<ComboResponse> paises { get; set; }
        public List<ComboResponse> tiposInstituciones { get; set; }
        public List<ComboResponse> sectorPublicoPrivado { get; set; }
    }
}
