
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class SectorInstitucionService : ISectorInstitucionService
    {
        private readonly ISectorInstitucionRepository _sectorInstitucionRepository;
        private readonly IMapper _mapper;
        public SectorInstitucionService(
            ISectorInstitucionRepository sectorInstitucionRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _sectorInstitucionRepository = sectorInstitucionRepository;
        }

        public async Task<IEnumerable<SectorInstitucionResponse>> GetAllAsync()
        {
            var lista = await  _sectorInstitucionRepository.GetAllAsync();

            return _mapper.Map<List<SectorInstitucionResponse>>(lista);
        }

        public async Task<SectorInstitucionResponse> GetByIdAsync(int id)
        {
            var entidad = await _sectorInstitucionRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<SectorInstitucionResponse>(entidad);

        }
    }
}