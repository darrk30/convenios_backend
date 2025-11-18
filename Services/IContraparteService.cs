using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IContraparteService
    {
        Task<IEnumerable<ContraparteResponse>> GetAllContraparteByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ContraparteResponse>> GetAllAsync();
        Task<ContraparteResponse> GetByIdAsync(int id);
        Task<ContraparteResponse> AddAsync(ContraparteRequest entidadRequest);
        Task<ContraparteResponse> UpdateAsync(int id, ContraparteRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
