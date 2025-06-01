using BL.Interfaces;
using DAL.Contexts;
using DAL.Interfaces;
using DTO.Request;
using DTO.Response;
using Util;

namespace BL.Services
{
    public class ConvenioService: AcuerdoService, IConvenioService
    {
        public ConvenioService(AcuerdosContext acuerdosContext, IAcuerdoDA acuerdoDA, IModalidadConvenioDA modalidadConvenioDA, IProponenteDA proponenteDA, ICoordinadorProponenteDA coordinadorProponenteDA, IIntegrante_X_AcuerdoDA integrante_X_AcuerdoDA, IAporteDA aporteDA, ICoordinadorExternoDA coordinadorExternoDA, IPaisDA paisDA) :
            base(acuerdosContext, acuerdoDA, modalidadConvenioDA, proponenteDA, coordinadorProponenteDA, integrante_X_AcuerdoDA, aporteDA, coordinadorExternoDA, paisDA)
        {
        }

        public async Task<AcuerdoResponse?> getConvenioById(int acuerdoId)
        {
            return await base.getAcuerdoById(acuerdoId);
        }

        public async Task<List<int>> getYearsCombo()
        {
            return await base.getYearsComboByTipoAcuerdoId(TipoAcuerdos.CONVENIO);
        }

        public async Task<PaginacionResponse<AcuerdoResponse>> getListaConvenios(ConveniosQueryParams queryParams)
        {
            return await base.getListaAcuerdos(queryParams, TipoAcuerdos.CONVENIO);
        }

        public async Task<int> guardarNuevoConvenio(AcuerdoRequest acuerdoRequest)
        {
            return await base.guardarNuevoAcuerdo(acuerdoRequest, TipoAcuerdos.CONVENIO, "convenio");
        }

        public async Task actualizarConvenio(int acuerdoId, AcuerdoRequest acuerdoRequest)
        {
            await base.actualizarAcuerdo(acuerdoId, acuerdoRequest, "convenio");
        }

        public async Task eliminarConvenio(int acuerdoId)
        {
            await base.eliminarAcuerdo(acuerdoId,  "convenio");
        }
        public async Task actualizarDatosConvenios(int acuerdoId, DatosITPRequest convenioRequest)
        {
            await base.actualizarDatosAcuerdos(acuerdoId, convenioRequest);
        }
        
        public async Task<DatosITPResponse?> getDatosConveniosById(int acuerdoId)
        {
           return await base.getDatosAcuerdosById(acuerdoId);
        }
        
        public async Task actualizarProponentes(int acuerdoId, List<ProponenteRequest> proponentesRequest)
        {
            await base.actualizarProponentesAcuerdo(acuerdoId, proponentesRequest);
        }

        public async Task<ContrapartesResponse?> getDatosContrapartesById(int acuerdoId)
        {
            return await base.getDatosContrapartesAcuerdosById(acuerdoId);
        }

        public async Task actualizarContrapartes(int acuerdoId, ContrapartesRequest contrapartesRequest)
        {
            await base.actualizarContrapartesAcuerdo(acuerdoId, contrapartesRequest);
        }
    }
}
