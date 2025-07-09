using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface IOficinaProponenteRepository
    {
        IQueryable<OficinaProponenteEntity> AsQueryable();
        Task<IEnumerable<OficinaProponenteEntity>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<OficinaProponenteEntity>> GetAllAsync();
        Task<OficinaProponenteEntity> GetByIdAsync(int id);
        Task<OficinaProponenteEntity> AddAsync(OficinaProponenteEntity entidad);
        Task<OficinaProponenteEntity> UpdateAsync(OficinaProponenteEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
