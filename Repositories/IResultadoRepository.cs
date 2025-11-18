using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface IResultadoRepository
    {
        IQueryable<ResultadoEntity> AsQueryable();
        Task<IEnumerable<ResultadoEntity>> GetAllResultadoByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ResultadoEntity>> GetAllAsync();
        Task<ResultadoEntity> GetByIdAsync(int id);
        Task<ResultadoEntity> AddAsync(ResultadoEntity entidad);
        Task<ResultadoEntity> UpdateAsync(ResultadoEntity entidad);
        Task DeleteAsync(int id);
    }
}
