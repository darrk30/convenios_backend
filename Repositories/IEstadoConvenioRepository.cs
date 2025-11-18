using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IEstadoConvenioRepository
    {
        IQueryable<EstadoConvenioEntity> AsQueryable();
        Task<IEnumerable<EstadoConvenioEntity>> GetAllAsync();
        Task<EstadoConvenioEntity> GetByIdAsync(int id);
        Task<EstadoConvenioEntity> AddAsync(EstadoConvenioEntity entidad);
        Task<EstadoConvenioEntity> UpdateAsync(EstadoConvenioEntity entidad);
        Task DeleteAsync(int id);
    }
}
