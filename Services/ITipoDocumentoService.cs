using System.Collections.Generic;
using wsConvenios.Entitys;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface ITipoDocumentoService
    {
        Task<IEnumerable<TipoDocumentoResponse>> GetAllAsync();
        Task<TipoDocumentoResponse> GetByIdAsync(int id);
        Task<TipoDocumentoResponse> AddAsync(TipoDocumentoRequest entidadRequest);
        Task<TipoDocumentoResponse> UpdateAsync(int id, TipoDocumentoRequest entidadRequest);
        Task DeleteAsync(int id);
    }
}
