using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface ITipoCoordinadorRepository
    {
        IQueryable<TipoCoordinadorEntity> AsQueryable();
        Task<IEnumerable<TipoCoordinadorEntity>> GetAllAsync();
        Task<TipoCoordinadorEntity> GetByIdAsync(int id);
        Task<TipoCoordinadorEntity> AddAsync(TipoCoordinadorEntity entidad);
        Task<TipoCoordinadorEntity> UpdateAsync(TipoCoordinadorEntity entidad);
        Task DeleteAsync(int id);
    }
}
