using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IPaisRepository
    {
        IQueryable<PaisEntity> AsQueryable();
        Task<IEnumerable<PaisEntity>> GetAllAsync();
        Task<PaisEntity> GetByIdAsync(int id);
        Task<PaisEntity> AddAsync(PaisEntity entidad);
        Task<PaisEntity> UpdateAsync(PaisEntity entidad);
        Task DeleteAsync(int id);
    }
}
