
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class TipoDocumentoService : ITipoDocumentoService
    {
        private readonly ITipoDocumentoRepository _tipoDocumentoRepository;
        private readonly IMapper _mapper;
        public TipoDocumentoService(
            ITipoDocumentoRepository tipoDocumentoRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _tipoDocumentoRepository = tipoDocumentoRepository;
        }

        public async Task<IEnumerable<TipoDocumentoResponse>> GetAllAsync()
        {
            var lista = await  _tipoDocumentoRepository.GetAllAsync();

            return _mapper.Map<List<TipoDocumentoResponse>>(lista);
        }

        public async Task<TipoDocumentoResponse> GetByIdAsync(int id)
        {
            var entidad = await _tipoDocumentoRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<TipoDocumentoResponse>(entidad);

        }

        public async Task<TipoDocumentoResponse> AddAsync(TipoDocumentoRequest entidadRequest)
        {
            var entidad = _mapper.Map<TipoDocumentoEntity>(entidadRequest);

            await _tipoDocumentoRepository.AddAsync(entidad);

            return _mapper.Map<TipoDocumentoResponse>(entidad);
        }

        public async Task<TipoDocumentoResponse> UpdateAsync(int id, TipoDocumentoRequest entidadRequest)
        {
            var entidad = await _tipoDocumentoRepository.GetByIdAsync(id);
            if (entidad == null) return new TipoDocumentoResponse{};
            
            entidad.txtCodigoTipoDocumento = entidadRequest.txtCodigoTipoDocumento;
            entidad.txtTipoDocumento = entidadRequest.txtTipoDocumento;

            await _tipoDocumentoRepository.UpdateAsync(entidad);

            return _mapper.Map<TipoDocumentoResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _tipoDocumentoRepository.DeleteAsync(id);
        }
    }
}