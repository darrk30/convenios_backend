using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IEvaluacionAnualService
    {
        Task<IEnumerable<EvaluacionAnualResponse>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<EvaluacionAnualResponse>> GetAllByTipoEvaluacionAsync(int tipoEvaluacion);
        Task<IEnumerable<SeguimientoMensualResponse>> GetAllEvaluacionMensualAsync(string anio);
        Task<IEnumerable<SeguimientoMensualResponse>> GetAllEvaluacionMensualFilteredAsync(string? anio, int? ideConvenio, int? ideOficinaProponente, int? ideContraparte);

        Task<IEnumerable<EvaluacionAnualResponse>> GetAllFilteredAsync(int tipoEvaluacion, string? anio, IEnumerable<int>? ideTipoConvenio , 
            int? ideEstadoConvenio, IEnumerable<int>? ideOficinaProponente, IEnumerable<int>? ideContraparte, IEnumerable<int>? idePais, int? ideConvenio);

        
        Task<IEnumerable<EvaluacionAnualResponse>> GetAllAsync();
        Task<IEnumerable<EvaluacionAnualResponse>> GetAllExportAsync(EvaluacionAnualReportingQuery filterData);
        Task<EvaluacionAnualResponse> GetByIdAsync(int id);
        Task<EvaluacionAnualResponse> AddAsync(EvaluacionAnualRequest entidadRequest);
        Task<EvaluacionAnualResponse> UpdateAsync(int id, EvaluacionAnualRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
