
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ExpedienteService : IExpedienteService
    {
        private readonly IExpedienteRepository _expedienteRepository;
        private readonly IMapper _mapper;
        public ExpedienteService(
            IExpedienteRepository expedienteRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _expedienteRepository = expedienteRepository;
        }

        public async Task<IEnumerable<ExpedienteResponse>> GetAllExpedienteByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _expedienteRepository.GetAllExpedienteByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<ExpedienteResponse>>(lista);
        }
        public async Task<IEnumerable<ExpedienteResponse>> GetAllAsync()
        {
            var lista = await  _expedienteRepository.GetAllAsync();

            return _mapper.Map<List<ExpedienteResponse>>(lista);
        }

        public async Task<ExpedienteResponse> GetByIdAsync(int id)
        {
            var entidad = await _expedienteRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ExpedienteResponse>(entidad);

        }

        public async Task<ExpedienteResponse> AddAsync(ExpedienteRequest entidadRequest)
        {
            var entidad = _mapper.Map<ExpedienteEntity>(entidadRequest);

            await _expedienteRepository.AddAsync(entidad);

            return _mapper.Map<ExpedienteResponse>(entidad);
        }

        public async Task<ExpedienteResponse> UpdateAsync(int id, ExpedienteRequest entidadRequest)
        {
            var entidad = await _expedienteRepository.GetByIdAsync(id);
            if (entidad == null) return new ExpedienteResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.txtExpediente = entidadRequest.txtExpediente;
            entidad.txtTipoDocumento = entidadRequest.txtTipoDocumento;
            entidad.txtNumeroDocumento = entidadRequest.txtNumeroDocumento;
            entidad.fecEmision = entidadRequest.fecEmision;
            entidad.txtAsunto = entidadRequest.txtAsunto;
            entidad.txtDependencia = entidadRequest.txtDependencia;
            // entidad.ideInstitucion = entidadRequest.ideInstitucion;
            // entidad.numAporteMonetario = entidadRequest.numAporteMonetario;
            // entidad.numAporteNoMonetario = entidadRequest.numAporteNoMonetario;

            await _expedienteRepository.UpdateAsync(entidad);

            return _mapper.Map<ExpedienteResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _expedienteRepository.DeleteAsync(id);
        }
    }
}