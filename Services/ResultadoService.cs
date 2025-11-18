
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ResultadoService : IResultadoService
    {
        private readonly IResultadoRepository _resultadoRepository;
        private readonly IMapper _mapper;
        public ResultadoService(
            IResultadoRepository resultadoRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _resultadoRepository = resultadoRepository;
        }

        public async Task<IEnumerable<ResultadoResponse>> GetAllResultadoByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _resultadoRepository.GetAllResultadoByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<ResultadoResponse>>(lista);
        }

        public async Task<IEnumerable<ResultadoResponse>> GetAllAsync()
        {
            var lista = await  _resultadoRepository.GetAllAsync();

            return _mapper.Map<List<ResultadoResponse>>(lista);
        }

        public async Task<ResultadoResponse> GetByIdAsync(int id)
        {
            var entidad = await _resultadoRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ResultadoResponse>(entidad);

        }

        public async Task<ResultadoResponse> AddAsync(ResultadoRequest entidadRequest)
        {
            var entidad = _mapper.Map<ResultadoEntity>(entidadRequest);

            await _resultadoRepository.AddAsync(entidad);

            return _mapper.Map<ResultadoResponse>(entidad);
        }

        public async Task<ResultadoResponse> UpdateAsync(int id, ResultadoRequest entidadRequest)
        {
            var entidad = await _resultadoRepository.GetByIdAsync(id);
            if (entidad == null) return new ResultadoResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.txtResultado = entidadRequest.txtResultado;
            entidad.txtDescripcion = entidadRequest.txtDescripcion;
                
            await _resultadoRepository.UpdateAsync(entidad);

            return _mapper.Map<ResultadoResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _resultadoRepository.DeleteAsync(id);
        }
    }
}