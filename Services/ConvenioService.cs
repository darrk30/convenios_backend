
using AutoMapper;
using wsConvenios.Entitys;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositorys;


namespace wsConvenios.Services
{
    public class ConvenioService : IConvenioService
    {
        private readonly IConvenioRepository _convenioRepository;
        private readonly IMapper _mapper;
        public ConvenioService(
            IConvenioRepository convenioRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _convenioRepository = convenioRepository;
        }

        public async Task<IEnumerable<ConvenioResponse>> GetAllAsync()
        {
            var lista = await _convenioRepository.GetAllAsync();

            return _mapper.Map<List<ConvenioResponse>>(lista);
        }

        public async Task<IEnumerable<ReporteResumenResponse>> GetAllExportToResumenAsync(ReportingQuery filterData)
        {
            var lista = await _convenioRepository.GetAllExportToResumenAsync(filterData);

            return _mapper.Map<List<ReporteResumenResponse>>(lista);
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


            await _convenioRepository.UpdateAsync(entidad);

            return _mapper.Map<ConvenioResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _convenioRepository.DeleteAsync(id);
        }
    }
}