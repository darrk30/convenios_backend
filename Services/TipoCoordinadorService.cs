
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class TipoCoordinadorService : ITipoCoordinadorService
    {
        private readonly ITipoCoordinadorRepository _tipoCoordinadorRepository;
        private readonly IMapper _mapper;
        public TipoCoordinadorService(
            ITipoCoordinadorRepository tipoCoordinadorRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _tipoCoordinadorRepository = tipoCoordinadorRepository;
        }

        public async Task<IEnumerable<TipoCoordinadorResponse>> GetAllAsync()
        {
            var lista = await  _tipoCoordinadorRepository.GetAllAsync();

            return _mapper.Map<List<TipoCoordinadorResponse>>(lista);
        }

        public async Task<TipoCoordinadorResponse> GetByIdAsync(int id)
        {
            var entidad = await _tipoCoordinadorRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<TipoCoordinadorResponse>(entidad);

        }

        public async Task<TipoCoordinadorResponse> AddAsync(TipoCoordinadorRequest entidadRequest)
        {
            var entidad = _mapper.Map<TipoCoordinadorEntity>(entidadRequest);

            await _tipoCoordinadorRepository.AddAsync(entidad);

            return _mapper.Map<TipoCoordinadorResponse>(entidad);
        }

        public async Task<TipoCoordinadorResponse> UpdateAsync(int id, TipoCoordinadorRequest entidadRequest)
        {
            var entidad = await _tipoCoordinadorRepository.GetByIdAsync(id);
            if (entidad == null) return new TipoCoordinadorResponse{};
            
            entidad.txtCodigoTipoCoordinador = entidadRequest.txtCodigoTipoCoordinador;
            entidad.txtTipoCoordinador = entidadRequest.txtTipoCoordinador;

            await _tipoCoordinadorRepository.UpdateAsync(entidad);

            return _mapper.Map<TipoCoordinadorResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _tipoCoordinadorRepository.DeleteAsync(id);
        }
    }
}