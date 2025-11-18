using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IArchivoService
    {
        Task<IEnumerable<ArchivoResponse>> GetAllResultadoByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ArchivoResponse>> GetAllAsync();
        Task<ArchivoResponse> GetByUuidAsync(Guid uuid);
        Task<ArchivoResponse> GetByIdAsync(int id);
        Task<ArchivoResponse> AddAsync(ArchivoRequest entidadRequest);
        Task<ArchivoResponse> UpdateAsync(int id, ArchivoRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
