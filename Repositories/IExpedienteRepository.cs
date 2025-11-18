using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IExpedienteRepository
    {
        IQueryable<ExpedienteEntity> AsQueryable();
        Task<IEnumerable<ExpedienteEntity>> GetAllExpedienteByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ExpedienteEntity>> GetAllAsync();
        Task<ExpedienteEntity> GetByIdAsync(int id);
        Task<ExpedienteEntity> AddAsync(ExpedienteEntity entidad);
        Task<ExpedienteEntity> UpdateAsync(ExpedienteEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
