using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ITipoInstitucionService
    {
        Task<IEnumerable<TipoInstitucionResponse>> GetAllAsync();
        Task<TipoInstitucionResponse> GetByIdAsync(int id);
    }
}
