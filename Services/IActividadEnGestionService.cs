using wsConvenios.Models;

namespace wsConvenios.Services
{
    public interface IActividadEnGestionService
    {
        Task<IEnumerable<ActividadEnGestionResponse>> GetAllByIdeEtapaEnGestionAsync(int ideEtapaEnGestion);
    }
}
