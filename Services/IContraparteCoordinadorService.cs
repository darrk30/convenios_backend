using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IContraparteCoordinadorService
    {
        Task<IEnumerable<ContraparteCoordinadorResponse>> GetAllAsync();
        Task<IEnumerable<ContraparteCoordinadorResponse>> GetAllContraparteCoordinadorByIdConvenioAsync(int ideConvenio);
        Task<ContraparteCoordinadorResponse> GetByIdAsync(int id);
        Task<ContraparteCoordinadorResponse> AddAsync(ContraparteCoordinadorRequest entidadRequest);
        Task<ContraparteCoordinadorResponse> UpdateAsync(int id, ContraparteCoordinadorRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
