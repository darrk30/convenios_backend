using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IOficinaService
    {
        Task<IEnumerable<OficinaResponse>> GetAllAsync();
        Task<OficinaResponse> GetByIdAsync(int id);
        Task<OficinaResponse> AddAsync(OficinaRequest entidadRequest);
        Task<OficinaResponse> UpdateAsync(int id, OficinaRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
