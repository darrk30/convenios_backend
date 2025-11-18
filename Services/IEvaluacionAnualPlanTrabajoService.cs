using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IEvaluacionAnualPlanTrabajoService
    {
        Task<IEnumerable<EvaluacionAnualPlanTrabajoResponse>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<EvaluacionAnualPlanTrabajoResponse>> GetAllAsync();
        Task<EvaluacionAnualPlanTrabajoResponse> GetByUuidAsync(Guid uuid);
        Task<EvaluacionAnualPlanTrabajoResponse> GetByIdAsync(int id);
        Task<EvaluacionAnualPlanTrabajoResponse> AddAsync(EvaluacionAnualPlanTrabajoRequest entidadRequest);
        Task<EvaluacionAnualPlanTrabajoResponse> UpdateAsync(int id, EvaluacionAnualPlanTrabajoRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
