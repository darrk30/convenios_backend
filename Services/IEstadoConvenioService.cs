using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IEstadoConvenioService
    {
        Task<IEnumerable<EstadoConvenioResponse>> GetAllAsync();
        Task<EstadoConvenioResponse> GetByIdAsync(int id);
        Task<EstadoConvenioResponse> AddAsync(EstadoConvenioRequest entidadRequest);
        Task<EstadoConvenioResponse> UpdateAsync(int id, EstadoConvenioRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
