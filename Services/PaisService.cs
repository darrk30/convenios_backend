
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class PaisService : IPaisService
    {
        private readonly IPaisRepository _paisRepository;
        private readonly IMapper _mapper;
        public PaisService(
            IPaisRepository paisRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _paisRepository = paisRepository;
        }

        public async Task<IEnumerable<PaisResponse>> GetAllAsync()
        {
            var lista = await  _paisRepository.GetAllAsync();

            return _mapper.Map<List<PaisResponse>>(lista);
        }

        public async Task<PaisResponse> GetByIdAsync(int id)
        {
            var entidad = await _paisRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<PaisResponse>(entidad);

        }

        public async Task<PaisResponse> AddAsync(PaisRequest entidadRequest)
        {
            var entidad = _mapper.Map<PaisEntity>(entidadRequest);

            await _paisRepository.AddAsync(entidad);

            return _mapper.Map<PaisResponse>(entidad);
        }

        public async Task<PaisResponse> UpdateAsync(int id, PaisRequest entidadRequest)
        {
            var entidad = await _paisRepository.GetByIdAsync(id);
            if (entidad == null) return new PaisResponse{};
            
            entidad.txtPais = entidadRequest.txtPais;

            await _paisRepository.UpdateAsync(entidad);

            return _mapper.Map<PaisResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _paisRepository.DeleteAsync(id);
        }
    }
}