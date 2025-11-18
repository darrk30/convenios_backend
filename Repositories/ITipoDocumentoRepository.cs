using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface ITipoDocumentoRepository
    {
        IQueryable<TipoDocumentoEntity> AsQueryable();
        Task<IEnumerable<TipoDocumentoEntity>> GetAllAsync();
        Task<TipoDocumentoEntity> GetByIdAsync(int id);
        Task<TipoDocumentoEntity> AddAsync(TipoDocumentoEntity entidad);
        Task<TipoDocumentoEntity> UpdateAsync(TipoDocumentoEntity entidad);
        Task DeleteAsync(int id);
    }
}
