using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IConvenioService
    {
        Task<IEnumerable<ConvenioResponse>> GetAllAsync(ConvenioQuery query);

        Task<IEnumerable<ConvenioResponse>> GetAllFilterAsync(int ideEstadoConvenio);
        Task<IEnumerable<ReporteResumenResponse>> GetAllExportToResumenAsync(ReportingQuery filterData);
        Task<IEnumerable<ReporteResumenEnGestionResponse>> GetAllEnGestionToResumenAsync(ReportingQuery filterData);
        Task<IEnumerable<ReporteDetalladoResponse>> GetAllExportToDetalladoAsync(ReportingQuery filterData);
        Task<ConvenioResponse> GetByUuidAsync(Guid uuid);
        Task<ConvenioResponse> GetByIdAsync(int id);
        Task<ConvenioResponse> AddAsync(ConvenioRequest entidadRequest);
        Task<ConvenioResponse> UpdateAsync(int id, ConvenioRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
