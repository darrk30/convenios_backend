using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface ITipoConvenioRepository
    {
        IQueryable<TipoConvenioEntity> AsQueryable();
        Task<IEnumerable<TipoConvenioEntity>> GetAllAsync();
        Task<TipoConvenioEntity> GetByIdAsync(int id);
        Task<TipoConvenioEntity> AddAsync(TipoConvenioEntity entidad);
        Task<TipoConvenioEntity> UpdateAsync(TipoConvenioEntity entidad);
        Task DeleteAsync(int id);
    }
}
