using wsConvenios.Entitys;


namespace wsConvenios.Repositorys
{
    public interface IConvenioRepository
    {
        IQueryable<ConvenioEntity> AsQueryable();
        Task<IEnumerable<VwReporteResumenEntity>> GetAllExportToResumenAsync();
        Task<IEnumerable<VwReporteDetalladoEntity>> GetAllExportToDetalladoAsync();
        Task<IEnumerable<ConvenioEntity>> GetAllAsync();
        Task<ConvenioEntity> GetByUuidAsync(Guid uuid);
        Task<ConvenioEntity> GetByIdAsync(int id);
        Task<ConvenioEntity> AddAsync(ConvenioEntity entidad);
        Task<ConvenioEntity> UpdateAsync(ConvenioEntity entidad);
        Task DeleteAsync(int id);
    }
}
