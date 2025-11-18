using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IArchivoRepository
    {
        IQueryable<ArchivoEntity> AsQueryable();
        Task<IEnumerable<ArchivoEntity>> GetAllResultadoByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ArchivoEntity>> GetAllAsync();
        Task<ArchivoEntity> GetByUuidAsync(Guid uuid);
        Task<ArchivoEntity> GetByIdAsync(int id);
        Task<ArchivoEntity> AddAsync(ArchivoEntity entidad);
        Task<ArchivoEntity> UpdateAsync(ArchivoEntity entidad);
        Task DeleteAsync(int id);
        Task DeleteByIdConvenioAsync(int ideConvenio);
    }
}
