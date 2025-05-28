using DTO.Request;
using DTO.Response;

namespace BL.Interfaces
{
    public interface IEstadoAcuerdoService
    {
        Task<EstadoAcuerdoResponse?> getEstadoAcuerdoById(int estadoAcuerdoId);
        Task<List<ComboResponse>> getCombo();
        Task<PaginacionResponse<EstadoAcuerdoResponse>> getListaEstadosAcuerdos(BasicPaginationQueryParams queryParams);
        Task guardarNuevoEstadoAcuerdo(EstadoAcuerdoRequest estadoAcuerdoRequest);
        Task actualizarEstadoAcuerdo(int estadoAcuerdoId, EstadoAcuerdoRequest estadoAcuerdoRequest);
        Task eliminarEstadoAcuerdo(int estadoAcuerdoId);
    }
}
