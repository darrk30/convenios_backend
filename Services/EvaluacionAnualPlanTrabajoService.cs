
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class EvaluacionAnualPlanTrabajoService : IEvaluacionAnualPlanTrabajoService
    {
        private readonly IEvaluacionAnualPlanTrabajoRepository _evaluacionAnualPlanTrabajoRepository;
        private readonly IMapper _mapper;
        public EvaluacionAnualPlanTrabajoService(
            IEvaluacionAnualPlanTrabajoRepository evaluacionAnualPlanTrabajoRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _evaluacionAnualPlanTrabajoRepository = evaluacionAnualPlanTrabajoRepository;
        }

        public async Task<IEnumerable<EvaluacionAnualPlanTrabajoResponse>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _evaluacionAnualPlanTrabajoRepository.GetAllByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<EvaluacionAnualPlanTrabajoResponse>>(lista);
        }

        public async Task<IEnumerable<EvaluacionAnualPlanTrabajoResponse>> GetAllAsync()
        {
            var lista = await _evaluacionAnualPlanTrabajoRepository.GetAllAsync();

            return _mapper.Map<List<EvaluacionAnualPlanTrabajoResponse>>(lista);
        }

        public async Task<EvaluacionAnualPlanTrabajoResponse> GetByUuidAsync(Guid uuid)
        {
            var entidad = await _evaluacionAnualPlanTrabajoRepository.GetByUuidAsync(uuid);
            if (entidad == null) return null;

            return _mapper.Map<EvaluacionAnualPlanTrabajoResponse>(entidad);

        }

        public async Task<EvaluacionAnualPlanTrabajoResponse> GetByIdAsync(int id)
        {
            var entidad = await _evaluacionAnualPlanTrabajoRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<EvaluacionAnualPlanTrabajoResponse>(entidad);

        }

        public async Task<EvaluacionAnualPlanTrabajoResponse> AddAsync(EvaluacionAnualPlanTrabajoRequest entidadRequest)
        {
            var entidad = _mapper.Map<EvaluacionAnualPlanTrabajoEntity>(entidadRequest);

            await _evaluacionAnualPlanTrabajoRepository.AddAsync(entidad);

            return _mapper.Map<EvaluacionAnualPlanTrabajoResponse>(entidad);
        }

        public async Task<EvaluacionAnualPlanTrabajoResponse> UpdateAsync(int id, EvaluacionAnualPlanTrabajoRequest entidadRequest)
        {
            var entidad = await _evaluacionAnualPlanTrabajoRepository.GetByIdAsync(id);
            if (entidad == null) return new EvaluacionAnualPlanTrabajoResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.txtInformacionPlanTrabajo = entidadRequest.txtInformacionPlanTrabajo;
            entidad.fecEvaluacion = entidadRequest.fecEvaluacion;
            entidad.txtArchivoEvidencia = entidadRequest.txtArchivoEvidencia;
            entidad.txtArchivoEvidenciaRuta = entidadRequest.txtArchivoEvidenciaRuta;
            
            await _evaluacionAnualPlanTrabajoRepository.UpdateAsync(entidad);

            return _mapper.Map<EvaluacionAnualPlanTrabajoResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _evaluacionAnualPlanTrabajoRepository.DeleteAsync(id);
        }
    }
}