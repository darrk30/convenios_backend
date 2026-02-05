using Microsoft.AspNetCore.Mvc;
using wsConvenios.Entities;
using wsConvenios.Models;


namespace wsConvenios.Repositories
{
    public interface IConvenioRepository
    {
        IQueryable<ConvenioEntity> AsQueryable();
        Task<IEnumerable<VwReporteResumenEntity>> GetAllExportToResumenAsync(ReportingQuery filterData);
        Task<IEnumerable<VwReporteResumenEnGestionEntity>> GetAllEnGestionToResumenAsync(ReportingQuery filterData);
        Task<IEnumerable<VwReporteDetalladoEntity>> GetAllExportToDetalladoAsync(ReportingQuery filterData);
        Task<IEnumerable<ConvenioEntity>> GetAllAsync(ConvenioQuery? query = null);
        Task<IEnumerable<ConvenioComboResponse>> GetComboAsync(ConvenioQuery? request = null);
        Task<ConvenioEntity> GetByUuidAsync(Guid uuid);
        Task<ConvenioEntity> GetByIdAsync(int id);
        Task<ConvenioEntity> AddAsync(ConvenioEntity entidad);
        Task<ConvenioEntity> UpdateAsync(ConvenioEntity entidad);
        Task DeleteAsync(int id);
    }
}
