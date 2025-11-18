using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IPersonaService
    {
        Task<IEnumerable<PersonaResponse>> GetAllPersonaByIdOficinaAsync(int ideOficina);
        Task<IEnumerable<PersonaResponse>> GetAllAsync();
        Task<PersonaResponse> GetByIdAsync(int id);
        Task<PersonaResponse> AddAsync(PersonaRequest entidadRequest);
        Task<PersonaResponse> UpdateAsync(int id, PersonaRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
