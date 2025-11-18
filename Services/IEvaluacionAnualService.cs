using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IEvaluacionAnualService
    {
        Task<IEnumerable<EvaluacionAnualResponse>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<EvaluacionAnualResponse>> GetAllAsync();
        Task<EvaluacionAnualResponse> GetByIdAsync(int id);
        Task<EvaluacionAnualResponse> AddAsync(EvaluacionAnualRequest entidadRequest);
        Task<EvaluacionAnualResponse> UpdateAsync(int id, EvaluacionAnualRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
