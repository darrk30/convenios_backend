
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class InstitucionService : IInstitucionService
    {
        private readonly IInstitucionRepository _institucionRepository;
        private readonly IMapper _mapper;
        public InstitucionService(
            IInstitucionRepository institucionRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _institucionRepository = institucionRepository;
        }

        public async Task<IEnumerable<InstitucionResponse>> GetAllAsync()
        {
            var lista = await  _institucionRepository.GetAllAsync();

            return _mapper.Map<List<InstitucionResponse>>(lista);
        }

        public async Task<InstitucionResponse> GetByIdAsync(int id)
        {
            var entidad = await _institucionRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<InstitucionResponse>(entidad);

        }

        public async Task<InstitucionResponse> AddAsync(InstitucionRequest entidadRequest)
        {
            var entidad = _mapper.Map<InstitucionEntity>(entidadRequest);

            await _institucionRepository.AddAsync(entidad);

            return _mapper.Map<InstitucionResponse>(entidad);
        }

        public async Task<InstitucionResponse> UpdateAsync(int id, InstitucionRequest entidadRequest)
        {
            var entidad = await _institucionRepository.GetByIdAsync(id);
            if (entidad == null) return new InstitucionResponse{};
            
            entidad.txtCodigoInstitucion = entidadRequest.txtCodigoInstitucion;
            entidad.txtInstitucion = entidadRequest.txtInstitucion;
            entidad.idePais = entidadRequest.idePais;
            entidad.ideTipoInstitucion = entidadRequest.ideTipoInstitucion;
            entidad.ideSectorInstitucion = entidadRequest.ideSectorInstitucion;
            entidad.numIdentificadorFiscal = entidadRequest.numIdentificadorFiscal;

            await _institucionRepository.UpdateAsync(entidad);

            return _mapper.Map<InstitucionResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _institucionRepository.DeleteAsync(id);
        }
    }
}