using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IPaisService
    {
        Task<IEnumerable<PaisResponse>> GetAllAsync();
        Task<PaisResponse> GetByIdAsync(int id);
        Task<PaisResponse> AddAsync(PaisRequest entidadRequest);
        Task<PaisResponse> UpdateAsync(int id, PaisRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
