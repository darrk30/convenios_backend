
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ContraparteCoordinadorService : IContraparteCoordinadorService
    {
        private readonly IContraparteCoordinadorRepository _contraparteCoordinadorRepository;
        private readonly IMapper _mapper;
        public ContraparteCoordinadorService(
            IContraparteCoordinadorRepository contraparteCoordinadorRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _contraparteCoordinadorRepository = contraparteCoordinadorRepository;
        }

        public async Task<IEnumerable<ContraparteCoordinadorResponse>> GetAllAsync()
        {
            var lista = await  _contraparteCoordinadorRepository.GetAllAsync();

            return _mapper.Map<List<ContraparteCoordinadorResponse>>(lista);
        }

        public async Task<IEnumerable<ContraparteCoordinadorResponse>> GetAllContraparteCoordinadorByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _contraparteCoordinadorRepository.GetAllContraparteCoordinadorByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<ContraparteCoordinadorResponse>>(lista);
        }

        public async Task<ContraparteCoordinadorResponse> GetByIdAsync(int id)
        {
            var entidad = await _contraparteCoordinadorRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ContraparteCoordinadorResponse>(entidad);

        }

        public async Task<ContraparteCoordinadorResponse> AddAsync(ContraparteCoordinadorRequest entidadRequest)
        {
            var entidad = _mapper.Map<ContraparteCoordinadorEntity>(entidadRequest);

            await _contraparteCoordinadorRepository.AddAsync(entidad);

            return _mapper.Map<ContraparteCoordinadorResponse>(entidad);
        }

        public async Task<ContraparteCoordinadorResponse> UpdateAsync(int id, ContraparteCoordinadorRequest entidadRequest)
        {
            var entidad = await _contraparteCoordinadorRepository.GetByIdAsync(id);
            if (entidad == null) return new ContraparteCoordinadorResponse{};
            
            entidad.ideContraparte = entidadRequest.ideContraparte;
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.ideTipoCoordinador = entidadRequest.ideTipoCoordinador;
            entidad.txtNombres = entidadRequest.txtNombres;
            entidad.txtCargo = entidadRequest.txtCargo;
            entidad.txtCorreoElectronico = entidadRequest.txtCorreoElectronico;            

            await _contraparteCoordinadorRepository.UpdateAsync(entidad);

            return _mapper.Map<ContraparteCoordinadorResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _contraparteCoordinadorRepository.DeleteAsync(id);
        }
    }
}