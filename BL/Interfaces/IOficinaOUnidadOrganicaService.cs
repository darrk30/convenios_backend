using DTO.Request;
using DTO.Response;

namespace BL.Interfaces
{
    public interface IOficinaOUnidadOrganicaService
    {
        Task<OficinaOUnidadOrganicaResponse?> getOficinaById(int oficinaId);
        Task<List<ComboResponse>> getCombo();
        Task<PaginacionResponse<OficinaOUnidadOrganicaResponse>> getListaOficinas(BasicPaginationQueryParams queryParams);
        Task guardarNuevaOficina(OficinaRequest oficinaRequest);
        Task actualizarOficina(int oficinaId, OficinaRequest oficinaRequest);
        Task eliminarOficina(int oficinaId);
    }
}
