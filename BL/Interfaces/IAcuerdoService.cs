using DTO.Request;
using DTO.Response;

namespace BL.Interfaces
{
    public interface IAcuerdoService
    {
        Task<AcuerdoResponse?> getAcuerdoById(int acuerdoId);
        Task<List<int>> getYearsComboByTipoAcuerdoId(int tipoAcuerdoId);
        Task<PaginacionResponse<AcuerdoResponse>> getListaAcuerdos(ConveniosQueryParams queryParams, int tipoAcuerdoId);
        Task<int> guardarNuevoAcuerdo(AcuerdoRequest acuerdoRequest, int tipoAcuerdoId, string nombreEntidad);
        Task actualizarAcuerdo(int acuerdoId, AcuerdoRequest acuerdoRequest, string entidadBuscada);
        Task eliminarAcuerdo(int acuerdoId, string entidadBuscada);
        Task actualizarDatosAcuerdos(int acuerdoId, DatosITPRequest convenioRequest);
        Task<DatosITPResponse?> getDatosAcuerdosById(int acuerdoId);
        Task actualizarProponentesAcuerdo(int acuerdoId, List<ProponenteRequest> proponentesRequest);
        Task actualizarContrapartesAcuerdo(int acuerdoId, ContrapartesRequest contrapartesRequest);
    }
}
