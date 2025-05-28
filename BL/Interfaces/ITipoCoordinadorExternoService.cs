using DTO.Response;

namespace BL.Interfaces
{
    public interface ITipoCoordinadorExternoService
    {
        Task<List<ComboResponse>> getCombo();
    }
}
