using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IOficinaRepository
    {
        IQueryable<OficinaEntity> AsQueryable();
        Task<IEnumerable<OficinaEntity>> GetAllAsync();
        Task<OficinaEntity> GetByIdAsync(int id);
        Task<OficinaEntity> AddAsync(OficinaEntity entidad);
        Task<OficinaEntity> UpdateAsync(OficinaEntity entidad);
        Task DeleteAsync(int id);
    }
}
