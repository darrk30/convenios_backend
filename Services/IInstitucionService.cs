using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IInstitucionService
    {
        Task<IEnumerable<InstitucionResponse>> GetAllAsync();
        Task<InstitucionResponse> GetByIdAsync(int id);
        Task<InstitucionResponse> AddAsync(InstitucionRequest entidadRequest);
        Task<InstitucionResponse> UpdateAsync(int id, InstitucionRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
