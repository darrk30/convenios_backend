using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface ITipoInstitucionRepository
    {
        IQueryable<TipoInstitucionEntity> AsQueryable();
        Task<IEnumerable<TipoInstitucionEntity>> GetAllAsync();
        Task<TipoInstitucionEntity> GetByIdAsync(int id);
        Task<TipoInstitucionEntity> AddAsync(TipoInstitucionEntity entidad);
        Task<TipoInstitucionEntity> UpdateAsync(TipoInstitucionEntity entidad);
        Task DeleteAsync(int id);
    }
}
