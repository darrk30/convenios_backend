using DTO.Response;

namespace BL.Interfaces
{
    public interface ITipoInstitucionService
    {
        Task<List<ComboResponse>> getCombo();
    }
}
