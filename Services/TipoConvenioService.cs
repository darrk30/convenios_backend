
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class TipoConvenioService : ITipoConvenioService
    {
        private readonly ITipoConvenioRepository _tipoConvenioRepository;
        private readonly IMapper _mapper;
        public TipoConvenioService(
            ITipoConvenioRepository tipoConvenioRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _tipoConvenioRepository = tipoConvenioRepository;
        }

        public async Task<IEnumerable<TipoConvenioResponse>> GetAllAsync()
        {
            var lista = await  _tipoConvenioRepository.GetAllAsync();

            return _mapper.Map<List<TipoConvenioResponse>>(lista);
        }

        public async Task<TipoConvenioResponse> GetByIdAsync(int id)
        {
            var entidad = await _tipoConvenioRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<TipoConvenioResponse>(entidad);

        }

        public async Task<TipoConvenioResponse> AddAsync(TipoConvenioRequest entidadRequest)
        {
            var entidad = _mapper.Map<TipoConvenioEntity>(entidadRequest);

            await _tipoConvenioRepository.AddAsync(entidad);

            return _mapper.Map<TipoConvenioResponse>(entidad);
        }

        public async Task<TipoConvenioResponse> UpdateAsync(int id, TipoConvenioRequest entidadRequest)
        {
            var entidad = await _tipoConvenioRepository.GetByIdAsync(id);
            if (entidad == null) return new TipoConvenioResponse{};
            
            entidad.txtCodigoTipoConvenio = entidadRequest.txtCodigoTipoConvenio;
            entidad.txtTipoConvenio = entidadRequest.txtTipoConvenio;

            await _tipoConvenioRepository.UpdateAsync(entidad);

            return _mapper.Map<TipoConvenioResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _tipoConvenioRepository.DeleteAsync(id);
        }
    }
}