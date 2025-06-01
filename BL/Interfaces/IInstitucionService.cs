using DTO.Response;

namespace BL.Interfaces
{
    public interface IInstitucionService
    {
        Task<List<ComboResponse>> getCombo();
        Task<InstitucionResponse?> getInstitucionById(int institucionId);
    }
}
