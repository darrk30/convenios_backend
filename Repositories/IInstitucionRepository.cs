using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface IInstitucionRepository
    {
        IQueryable<InstitucionEntity> AsQueryable();
        Task<IEnumerable<InstitucionEntity>> GetAllAsync();
        Task<InstitucionEntity> GetByIdAsync(int id);
        Task<InstitucionEntity> AddAsync(InstitucionEntity entidad);
        Task<InstitucionEntity> UpdateAsync(InstitucionEntity entidad);
        Task DeleteAsync(int id);
    }
}
