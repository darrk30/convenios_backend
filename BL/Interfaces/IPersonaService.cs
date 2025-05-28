using DTO.Response;

namespace BL.Interfaces
{
    public interface IPersonaService
    {
        Task<List<ComboResponse>> getComboByOficinaId(int oficinaId);
    }
}
