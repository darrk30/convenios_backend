using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IOficinaProponenteService
    {
        Task<IEnumerable<OficinaProponenteResponse>> GetAllByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<OficinaProponenteResponse>> GetAllAsync();
        Task<OficinaProponenteResponse> GetByIdAsync(int id);
        Task<OficinaProponenteResponse> AddAsync(OficinaProponenteRequest entidadRequest);
        Task<OficinaProponenteResponse> UpdateAsync(int id, OficinaProponenteRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
