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
        Task guardarDatosAcuerdos(int acuerdoId, DatosITPRequest convenioRequest);
        Task guardarProponentesAcuerdo(int acuerdoId, List<ProponenteRequest> proponentesRequest);
        Task guardarContrapartesAcuerdo(int acuerdoId, ContrapartesRequest contrapartesRequest);
    }
}
