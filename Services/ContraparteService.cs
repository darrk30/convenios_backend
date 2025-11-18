
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ContraparteService : IContraparteService
    {
        private readonly IContraparteRepository _contraparteRepository;
        private readonly IMapper _mapper;
        public ContraparteService(
            IContraparteRepository contraparteRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _contraparteRepository = contraparteRepository;
        }

        public async Task<IEnumerable<ContraparteResponse>> GetAllContraparteByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _contraparteRepository.GetAllContraparteByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<ContraparteResponse>>(lista);
        }
        public async Task<IEnumerable<ContraparteResponse>> GetAllAsync()
        {
            var lista = await  _contraparteRepository.GetAllAsync();

            return _mapper.Map<List<ContraparteResponse>>(lista);
        }

        public async Task<ContraparteResponse> GetByIdAsync(int id)
        {
            var entidad = await _contraparteRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ContraparteResponse>(entidad);

        }

        public async Task<ContraparteResponse> AddAsync(ContraparteRequest entidadRequest)
        {
            var entidad = _mapper.Map<ContraparteEntity>(entidadRequest);

            await _contraparteRepository.AddAsync(entidad);

            return _mapper.Map<ContraparteResponse>(entidad);
        }

        public async Task<ContraparteResponse> UpdateAsync(int id, ContraparteRequest entidadRequest)
        {
            var entidad = await _contraparteRepository.GetByIdAsync(id);
            if (entidad == null) return new ContraparteResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.ideInstitucion = entidadRequest.ideInstitucion;
            entidad.numAporteMonetario = entidadRequest.numAporteMonetario;
            entidad.numAporteNoMonetario = entidadRequest.numAporteNoMonetario;
              
            await _contraparteRepository.UpdateAsync(entidad);

            return _mapper.Map<ContraparteResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _contraparteRepository.DeleteAsync(id);
        }
    }
}