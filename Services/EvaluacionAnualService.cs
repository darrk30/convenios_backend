
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class EvaluacionAnualService : IEvaluacionAnualService
    {
        private readonly IEvaluacionAnualRepository _evaluacionAnualRepository;
        private readonly IMapper _mapper;
        public EvaluacionAnualService(
            IEvaluacionAnualRepository evaluacionAnualRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _evaluacionAnualRepository = evaluacionAnualRepository;
        }

        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _evaluacionAnualRepository.GetAllByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);
        }

        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllAsync()
        {
            var lista = await _evaluacionAnualRepository.GetAllAsync();

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);
        }

        public async Task<EvaluacionAnualResponse> GetByIdAsync(int id)
        {
            var entidad = await _evaluacionAnualRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<EvaluacionAnualResponse>(entidad);

        }

        public async Task<EvaluacionAnualResponse> AddAsync(EvaluacionAnualRequest entidadRequest)
        {
            var entidad = _mapper.Map<EvaluacionAnualEntity>(entidadRequest);

            await _evaluacionAnualRepository.AddAsync(entidad);

            return _mapper.Map<EvaluacionAnualResponse>(entidad);
        }

        public async Task<EvaluacionAnualResponse> UpdateAsync(int id, EvaluacionAnualRequest entidadRequest)
        {
            var entidad = await _evaluacionAnualRepository.GetByIdAsync(id);
            if (entidad == null) return new EvaluacionAnualResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.txtActividadEjecutada = entidadRequest.txtActividadEjecutada;
            entidad.txtActividadProgramada = entidadRequest.txtActividadProgramada;
            entidad.txtProblemaPresentado = entidadRequest.txtProblemaPresentado;
            entidad.txtPrincipalLogro = entidadRequest.txtPrincipalLogro;
            entidad.txtLeccionAprendida = entidadRequest.txtLeccionAprendida;
            entidad.bitExtension = entidadRequest.bitExtension;
            entidad.fecEvaluacion = entidadRequest.fecEvaluacion;
            entidad.txtActividadEspecifica = entidadRequest.txtActividadEspecifica;
            
            await _evaluacionAnualRepository.UpdateAsync(entidad);

            return _mapper.Map<EvaluacionAnualResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _evaluacionAnualRepository.DeleteAsync(id);
        }
    }
}