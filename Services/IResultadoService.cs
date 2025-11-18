using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IResultadoService
    {
        Task<IEnumerable<ResultadoResponse>> GetAllResultadoByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ResultadoResponse>> GetAllAsync();
        Task<ResultadoResponse> GetByIdAsync(int id);
        Task<ResultadoResponse> AddAsync(ResultadoRequest entidadRequest);
        Task<ResultadoResponse> UpdateAsync(int id, ResultadoRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
