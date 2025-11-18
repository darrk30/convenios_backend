using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ITipoConvenioService
    {
        Task<IEnumerable<TipoConvenioResponse>> GetAllAsync();
        Task<TipoConvenioResponse> GetByIdAsync(int id);
        Task<TipoConvenioResponse> AddAsync(TipoConvenioRequest entidadRequest);
        Task<TipoConvenioResponse> UpdateAsync(int id, TipoConvenioRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
