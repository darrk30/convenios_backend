using DTO.Response;

namespace BL.Interfaces
{
    public interface ISectorPublicoPrivadoService
    {
        Task<List<ComboResponse>> getCombo();
    }
}
