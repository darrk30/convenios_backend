using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ISectorInstitucionService
    {
        Task<IEnumerable<SectorInstitucionResponse>> GetAllAsync();
        Task<SectorInstitucionResponse> GetByIdAsync(int id);
    }
}
