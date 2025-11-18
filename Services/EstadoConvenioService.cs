
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class EstadoConvenioService : IEstadoConvenioService
    {
        private readonly IEstadoConvenioRepository _estadoConvenioRepository;
        private readonly IMapper _mapper;
        public EstadoConvenioService(
            IEstadoConvenioRepository estadoConvenioRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _estadoConvenioRepository = estadoConvenioRepository;
        }

        public async Task<IEnumerable<EstadoConvenioResponse>> GetAllAsync()
        {
            var lista = await  _estadoConvenioRepository.GetAllAsync();

            return _mapper.Map<List<EstadoConvenioResponse>>(lista);
        }

        public async Task<EstadoConvenioResponse> GetByIdAsync(int id)
        {
            var entidad = await _estadoConvenioRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<EstadoConvenioResponse>(entidad);

        }

        public async Task<EstadoConvenioResponse> AddAsync(EstadoConvenioRequest entidadRequest)
        {
            var entidad = _mapper.Map<EstadoConvenioEntity>(entidadRequest);

            await _estadoConvenioRepository.AddAsync(entidad);

            return _mapper.Map<EstadoConvenioResponse>(entidad);
        }

        public async Task<EstadoConvenioResponse> UpdateAsync(int id, EstadoConvenioRequest entidadRequest)
        {
            var entidad = await _estadoConvenioRepository.GetByIdAsync(id);
            if (entidad == null) return new EstadoConvenioResponse{};
            
            entidad.txtCodigoEstadoConvenio = entidadRequest.txtCodigoEstadoConvenio;
            entidad.txtEstadoConvenio = entidadRequest.txtEstadoConvenio;
            
            await _estadoConvenioRepository.UpdateAsync(entidad);

            return _mapper.Map<EstadoConvenioResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _estadoConvenioRepository.DeleteAsync(id);
        }
    }
}