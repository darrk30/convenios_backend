using wsConvenios.Entities;


namespace wsConvenios.Repositories
{
    public interface ISectorInstitucionRepository
    {
        IQueryable<SectorInstitucionEntity> AsQueryable();
        Task<IEnumerable<SectorInstitucionEntity>> GetAllAsync();
        Task<SectorInstitucionEntity> GetByIdAsync(int id);
        Task<SectorInstitucionEntity> AddAsync(SectorInstitucionEntity entidad);
        Task<SectorInstitucionEntity> UpdateAsync(SectorInstitucionEntity entidad);
        Task DeleteAsync(int id);
    }
}
