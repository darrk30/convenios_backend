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
        Task guardarDatosConvenios(int acuerdoId, DatosITPRequest convenioRequest);
        Task guardarProponentes(int acuerdoId, List<ProponenteRequest> proponentesRequest);
        Task guardarContrapartes(int acuerdoId, ContrapartesRequest contrapartesRequest);
    }
}
