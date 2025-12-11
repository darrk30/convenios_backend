using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IExpedienteService
    {
        Task<IEnumerable<ExpedienteResponse>> GetAllExpedienteByIdConvenioAsync(int ideConvenio);
        Task<DatosGeneralesExpedienteResponse?> GetDatosGeneralesByIdConvenioAsync(int ideConvenio);
        Task<IEnumerable<ExpedienteResponse>> GetAllAsync();
        Task<ExpedienteResponse> GetByIdAsync(int id);
        Task<ExpedienteResponse> AddAsync(ExpedienteRequest entidadRequest);
        Task<ExpedienteResponse> UpdateAsync(int id, ExpedienteRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
