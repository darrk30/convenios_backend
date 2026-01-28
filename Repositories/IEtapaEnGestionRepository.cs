using wsConvenios.Entities;

namespace wsConvenios.Repositories
{
    public interface IEtapaEnGestionRepository
    {
        Task<IEnumerable<EtapaEnGestionEntity>> GetAllAsync();
    }
}
