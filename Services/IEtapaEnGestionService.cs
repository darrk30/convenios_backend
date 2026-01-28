using wsConvenios.Models;

namespace wsConvenios.Services
{
    public interface IEtapaEnGestionService
    {
        Task<IEnumerable<EtapaEnGestionResponse>> GetAllAsync();
    }
}
