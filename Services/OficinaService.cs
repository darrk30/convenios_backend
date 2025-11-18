
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class OficinaService : IOficinaService
    {
        private readonly IOficinaRepository _oficinaRepository;
        private readonly IMapper _mapper;
        public OficinaService(
            IOficinaRepository oficinaRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _oficinaRepository = oficinaRepository;
        }

        public async Task<IEnumerable<OficinaResponse>> GetAllAsync()
        {
            var lista = await  _oficinaRepository.GetAllAsync();

            return _mapper.Map<List<OficinaResponse>>(lista);
        }

        public async Task<OficinaResponse> GetByIdAsync(int id)
        {
            var entidad = await _oficinaRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<OficinaResponse>(entidad);

        }

        public async Task<OficinaResponse> AddAsync(OficinaRequest entidadRequest)
        {
            var entidad = _mapper.Map<OficinaEntity>(entidadRequest);

            await _oficinaRepository.AddAsync(entidad);

            return _mapper.Map<OficinaResponse>(entidad);
        }

        public async Task<OficinaResponse> UpdateAsync(int id, OficinaRequest entidadRequest)
        {
            var entidad = await _oficinaRepository.GetByIdAsync(id);
            if (entidad == null) return new OficinaResponse{};
            
            entidad.txtCodigoOficina = entidadRequest.txtCodigoOficina;
            entidad.txtOficina = entidadRequest.txtOficina;
            
            await _oficinaRepository.UpdateAsync(entidad);

            return _mapper.Map<OficinaResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _oficinaRepository.DeleteAsync(id);
        }
    }
}