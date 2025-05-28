using DTO.Request;
using DTO.Response;

namespace BL.Interfaces
{
    public interface IModalidadConvenioService
    {
        Task<ModalidadConvenioResponse?> getModalidadConvenioById(int modalidadConvenioId);
        Task<List<ComboResponse>> getCombo();
        Task<PaginacionResponse<ModalidadConvenioResponse>> getListaModalidadesConvenio(BasicPaginationQueryParams queryParams);
        Task guardarNuevaModalidadConvenio(ModalidadConvenioRequest modalidadConvenioRequest);
        Task actualizarModalidadConvenio(int modalidadConvenioId, ModalidadConvenioRequest modalidadConvenioRequest);
        Task eliminarModalidadConvenio(int modalidadConvenioId);
    }
}
