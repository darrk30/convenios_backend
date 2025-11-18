using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IModalidadConvenioService
    {
        Task<IEnumerable<ModalidadConvenioResponse>> GetAllAsync();
        Task<ModalidadConvenioResponse> GetByIdAsync(int id);
        Task<ModalidadConvenioResponse> AddAsync(ModalidadConvenioRequest entidadRequest);
        Task<ModalidadConvenioResponse> UpdateAsync(int id, ModalidadConvenioRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
