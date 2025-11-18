
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class OficinaProponenteService : IOficinaProponenteService
    {
        private readonly IOficinaProponenteRepository _oficinaProponenteRepository;
        private readonly IMapper _mapper;
        public OficinaProponenteService(
            IOficinaProponenteRepository oficinaProponenteRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _oficinaProponenteRepository = oficinaProponenteRepository;
        }

        public async Task<IEnumerable<OficinaProponenteResponse>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _oficinaProponenteRepository.GetAllByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<OficinaProponenteResponse>>(lista);
        }

        public async Task<IEnumerable<OficinaProponenteResponse>> GetAllAsync()
        {
            var lista = await _oficinaProponenteRepository.GetAllAsync();

            return _mapper.Map<List<OficinaProponenteResponse>>(lista);
        }

        public async Task<OficinaProponenteResponse> GetByIdAsync(int id)
        {
            var entidad = await _oficinaProponenteRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<OficinaProponenteResponse>(entidad);

        }

        public async Task<OficinaProponenteResponse> AddAsync(OficinaProponenteRequest entidadRequest)
        {
            var entidad = _mapper.Map<OficinaProponenteEntity>(entidadRequest);

            await _oficinaProponenteRepository.AddAsync(entidad);

            return _mapper.Map<OficinaProponenteResponse>(entidad);
        }

        public async Task<OficinaProponenteResponse> UpdateAsync(int id, OficinaProponenteRequest entidadRequest)
        {
            var entidad = await _oficinaProponenteRepository.GetByIdAsync(id);
            if (entidad == null) return new OficinaProponenteResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.ideOficina = entidadRequest.ideOficina;
            entidad.ideCoordinadorTitular = entidadRequest.ideCoordinadorTitular;
            entidad.ideCoordinadorAlterno = entidadRequest.ideCoordinadorAlterno;
            entidad.numAporteMonetario = entidadRequest.numAporteMonetario;
            entidad.numAporteNoMonetario = entidadRequest.numAporteNoMonetario;
            
            await _oficinaProponenteRepository.UpdateAsync(entidad);

            return _mapper.Map<OficinaProponenteResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _oficinaProponenteRepository.DeleteAsync(id);
        }
    }
}