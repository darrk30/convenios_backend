using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IContraparteRepository
    {
        IQueryable<ContraparteEntity> AsQueryable();
        Task<IEnumerable<ContraparteEntity>> GetAllContraparteByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ContraparteEntity>> GetAllAsync();
        Task<ContraparteEntity> GetByIdAsync(int id);
        Task<ContraparteEntity> AddAsync(ContraparteEntity entidad);
        Task<ContraparteEntity> UpdateAsync(ContraparteEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
