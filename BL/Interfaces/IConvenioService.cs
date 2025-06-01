using DTO.Request;
using DTO.Response;

namespace BL.Interfaces
{
    public interface IConvenioService
    {
        Task<AcuerdoResponse?> getConvenioById(int acuerdoId);
        Task<List<int>> getYearsCombo();
        Task<PaginacionResponse<AcuerdoResponse>> getListaConvenios(ConveniosQueryParams queryParams);
        Task<int> guardarNuevoConvenio(AcuerdoRequest acuerdoRequest);
        Task actualizarConvenio(int acuerdoId, AcuerdoRequest acuerdoRequest);
        Task eliminarConvenio(int acuerdoId);
        Task actualizarDatosConvenios(int acuerdoId, DatosITPRequest convenioRequest);
        Task<DatosITPResponse?> getDatosConveniosById(int acuerdoId);
        Task actualizarProponentes(int acuerdoId, List<ProponenteRequest> proponentesRequest);
        Task<ContrapartesResponse?> getDatosContrapartesById(int acuerdoId);
        Task actualizarContrapartes(int acuerdoId, ContrapartesRequest contrapartesRequest);
    }
}
