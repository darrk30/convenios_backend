
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ArchivoService : IArchivoService
    {
        private readonly IArchivoRepository _archivoRepository;
        private readonly IMapper _mapper;
        public ArchivoService(
            IArchivoRepository archivoRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _archivoRepository = archivoRepository;
        }

        public async Task<IEnumerable<ArchivoResponse>> GetAllResultadoByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _archivoRepository.GetAllResultadoByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<ArchivoResponse>>(lista);
        }

        public async Task<IEnumerable<ArchivoResponse>> GetAllAsync()
        {
            var lista = await _archivoRepository.GetAllAsync();

            return _mapper.Map<List<ArchivoResponse>>(lista);
        }

        public async Task<ArchivoResponse> GetByUuidAsync(Guid uuid)
        {
            var entidad = await _archivoRepository.GetByUuidAsync(uuid);
            if (entidad == null) return null;

            return _mapper.Map<ArchivoResponse>(entidad);

        }

        public async Task<ArchivoResponse> GetByIdAsync(int id)
        {
            var entidad = await _archivoRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ArchivoResponse>(entidad);

        }

        public async Task<ArchivoResponse> AddAsync(ArchivoRequest entidadRequest)
        {
            var entidad = _mapper.Map<ArchivoEntity>(entidadRequest);

            await _archivoRepository.AddAsync(entidad);

            return _mapper.Map<ArchivoResponse>(entidad);
        }

        public async Task<ArchivoResponse> UpdateAsync(int id, ArchivoRequest entidadRequest)
        {
            var entidad = await _archivoRepository.GetByIdAsync(id);
            if (entidad == null) return new ArchivoResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.ideTipoDocumento = entidadRequest.ideTipoDocumento;
            entidad.txtArchivo = entidadRequest.txtArchivo;
            entidad.txtArchivoRuta = entidadRequest.txtArchivoRuta;
            entidad.txtTipoDocumentoOtro = entidadRequest.txtTipoDocumentoOtro;
            
            await _archivoRepository.UpdateAsync(entidad);

            return _mapper.Map<ArchivoResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _archivoRepository.DeleteAsync(id);
        }
    }
}