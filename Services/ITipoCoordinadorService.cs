using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ITipoCoordinadorService
    {
        Task<IEnumerable<TipoCoordinadorResponse>> GetAllAsync();
        Task<TipoCoordinadorResponse> GetByIdAsync(int id);
        Task<TipoCoordinadorResponse> AddAsync(TipoCoordinadorRequest entidadRequest);
        Task<TipoCoordinadorResponse> UpdateAsync(int id, TipoCoordinadorRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
