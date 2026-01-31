
using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Context;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ConvenioService : IConvenioService
    {
        private readonly IConvenioRepository _convenioRepository;
        private readonly  IArchivoRepository _archivoRepository;
        private readonly IContraparteCoordinadorRepository _contraparteCoordinadorRepository;        
        private readonly IContraparteRepository _contraparteRepository;
        private readonly IEvaluacionAnualRepository _evaluacionAnualRepository;       
        private readonly IEvaluacionAnualPlanTrabajoRepository _evaluacionAnualPlanTrabajoRepository;
        private readonly INotificacionRepository _notificacionRepository;
        private readonly IOficinaProponenteRepository _oficinaProponenteRepository;
        private readonly IMapper _mapper;
        public ConvenioService(
            IConvenioRepository convenioRepository,
            IArchivoRepository archivoRepository,
            IContraparteCoordinadorRepository contraparteCoordinadorRepository,
            IContraparteRepository contraparteRepository,
            IEvaluacionAnualRepository evaluacionAnualRepository,
            IEvaluacionAnualPlanTrabajoRepository evaluacionAnualPlanTrabajoRepository,
            INotificacionRepository notificacionRepository,
            IOficinaProponenteRepository oficinaProponenteRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _convenioRepository = convenioRepository;
            _archivoRepository = archivoRepository;
            _contraparteCoordinadorRepository = contraparteCoordinadorRepository;
            _contraparteRepository = contraparteRepository;
            _evaluacionAnualRepository = evaluacionAnualRepository;
            _evaluacionAnualPlanTrabajoRepository = evaluacionAnualPlanTrabajoRepository;
            _notificacionRepository = notificacionRepository;
            _oficinaProponenteRepository = oficinaProponenteRepository;
        }

        public async Task<IEnumerable<ConvenioResponse>> GetAllAsync(ConvenioQuery query)
        {
            var lista = await _convenioRepository.GetAllAsync(query);

            return _mapper.Map<List<ConvenioResponse>>(lista);
        }

        public async Task<IEnumerable<ConvenioResponse>> GetAllFilterAsync(int ideEstadoConvenio)
        {
            var lista = await _convenioRepository.GetAllAsync();

            var filtrado = lista.Where(x => x.ideEstadoConvenio == ideEstadoConvenio);

            return _mapper.Map<List<ConvenioResponse>>(filtrado);
        }

       public async Task<IEnumerable<ReporteResumenResponse>> GetAllExportToResumenAsync(ReportingQuery filterData)
        {
            var lista = await _convenioRepository.GetAllExportToResumenAsync(filterData);

            return _mapper.Map<List<ReporteResumenResponse>>(lista);
        }

        public async Task<IEnumerable<ReporteResumenEnGestionResponse>> GetAllEnGestionToResumenAsync(ReportingQuery filterData)
        {
            var lista = await _convenioRepository.GetAllEnGestionToResumenAsync(filterData);

            return _mapper.Map<List<ReporteResumenEnGestionResponse>>(lista);
        }

        public async Task<IEnumerable<ReporteDetalladoResponse>> GetAllExportToDetalladoAsync(ReportingQuery filterData)
        {
            var lista = await _convenioRepository.GetAllExportToDetalladoAsync(filterData);

            return _mapper.Map<List<ReporteDetalladoResponse>>(lista);
        }

        public async Task<ConvenioResponse> GetByUuidAsync(Guid uuid)
        {
            var entidad = await _convenioRepository.GetByUuidAsync(uuid);
            if (entidad == null) return null;

            return _mapper.Map<ConvenioResponse>(entidad);

        }

        public async Task<ConvenioResponse> GetByIdAsync(int id)
        {
            var entidad = await _convenioRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ConvenioResponse>(entidad);

        }

        public async Task<ConvenioResponse> AddAsync(ConvenioRequest entidadRequest)
        {

            var entidad = _mapper.Map<ConvenioEntity>(entidadRequest);

            await _convenioRepository.AddAsync(entidad);

            return _mapper.Map<ConvenioResponse>(entidad);
        }

        public async Task<ConvenioResponse> UpdateAsync(int id, ConvenioRequest entidadRequest)
        {
            var entidad = await _convenioRepository.GetByIdAsync(id);
            if (entidad == null) return new ConvenioResponse{};
            
            entidad.ideEstadoConvenio = entidadRequest.ideEstadoConvenio;
            entidad.ideModalidadConvenio = entidadRequest.ideModalidadConvenio;
            entidad.ideTipoConvenio = entidadRequest.ideTipoConvenio;
            entidad.txtConvenio = entidadRequest.txtConvenio;
            entidad.txtObjetivoConvenio = entidadRequest.txtObjetivoConvenio;
            entidad.fecSuscripcion = entidadRequest.fecSuscripcion;
            entidad.fecInicio = entidadRequest.fecInicio;
            entidad.fecFinalizacion = entidadRequest.fecFinalizacion;
            entidad.bitPlanTrabajo = entidadRequest.bitPlanTrabajo;
            entidad.bitRenovacion = entidadRequest.bitRenovacion;
            entidad.fecInicioRenovacion = entidadRequest.fecInicioRenovacion;
            entidad.fecFinRenovacion = entidadRequest.fecFinRenovacion;
            entidad.txtObservacion = entidadRequest.txtObservacion;
            entidad.uuid = entidadRequest.uuid;
            // entidad.ideOficinaProponente = entidadRequest.ideOficinaProponente;
            // entidad.numAporteMonetario = entidadRequest.numAporteMonetario;
            // entidad.numAporteNoMonetario = entidadRequest.numAporteNoMonetario;
            // entidad.ideOrganoEjecutor = entidadRequest.ideOrganoEjecutor;
            // entidad.ideCoordinadorTitular = entidadRequest.ideCoordinadorTitular;
            // entidad.ideCoordinadorAlterno = entidadRequest.ideCoordinadorAlterno;
            entidad.txtObjetivoGeneralPlanTrabajo = entidadRequest.txtObjetivoGeneralPlanTrabajo;
            entidad.fecCulminacionPlanTrabajo = entidadRequest.fecCulminacionPlanTrabajo;
            entidad.txtArchivoBaseLegal = entidadRequest.txtArchivoBaseLegal;
            entidad.txtArchivoBaseLegalRuta = entidadRequest.txtArchivoBaseLegalRuta;
            entidad.numCostoTotalMonetario = entidadRequest.numCostoTotalMonetario;
            entidad.ideEtapaEnGestion = entidadRequest.ideEtapaEnGestion;
            entidad.ideActividadEnGestion = entidadRequest.ideActividadEnGestion;
            entidad.ideResponsableOPPM = entidadRequest.ideResponsableOPPM;


            await _convenioRepository.UpdateAsync(entidad);

            return _mapper.Map<ConvenioResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _archivoRepository.DeleteByIdConvenioAsync(id);
            await _contraparteCoordinadorRepository.DeleteByIdConvenioAsync(id);
            await _contraparteRepository.DeleteByIdConvenioAsync(id);
            await _evaluacionAnualPlanTrabajoRepository.DeleteByIdConvenioAsync(id);
            await _evaluacionAnualRepository.DeleteByIdConvenioAsync(id);
            await _notificacionRepository.DeleteByIdConvenioAsync(id);
            await _oficinaProponenteRepository.DeleteByIdConvenioAsync(id);
            await _convenioRepository.DeleteAsync(id);
        }
    }
}