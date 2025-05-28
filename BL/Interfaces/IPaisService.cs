using DTO.Response;

namespace BL.Interfaces
{
    public interface IPaisService
    {
        Task<List<ComboResponse>> getCombo();
    }
}
