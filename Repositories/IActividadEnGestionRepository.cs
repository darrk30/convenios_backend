using wsConvenios.Entities;

namespace wsConvenios.Repositories
{
    public interface IActividadEnGestionRepository
    {
        Task<IEnumerable<ActividadEnGestionEntity>> GetAllByIdeEtapaEnGestionAsync(int ideEtapaEnGestion);
    }
}
