
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class TipoInstitucionService : ITipoInstitucionService
    {
        private readonly ITipoInstitucionRepository _tipoInstitucionRepository;
        private readonly IMapper _mapper;
        public TipoInstitucionService(
            ITipoInstitucionRepository tipoInstitucionRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _tipoInstitucionRepository = tipoInstitucionRepository;
        }

        public async Task<IEnumerable<TipoInstitucionResponse>> GetAllAsync()
        {
            var lista = await  _tipoInstitucionRepository.GetAllAsync();

            return _mapper.Map<List<TipoInstitucionResponse>>(lista);
        }

        public async Task<TipoInstitucionResponse> GetByIdAsync(int id)
        {
            var entidad = await _tipoInstitucionRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<TipoInstitucionResponse>(entidad);

        }
    }
}