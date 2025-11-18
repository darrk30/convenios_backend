
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class PersonaService : IPersonaService
    {
        private readonly IPersonaRepository _personaRepository;
        private readonly IMapper _mapper;
        public PersonaService(
            IPersonaRepository personaRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _personaRepository = personaRepository;
        }

        public async Task<IEnumerable<PersonaResponse>> GetAllAsync()
        {
            var lista = await  _personaRepository.GetAllAsync();

            return _mapper.Map<List<PersonaResponse>>(lista);
        }

        public async Task<IEnumerable<PersonaResponse>> GetAllPersonaByIdOficinaAsync(int ideOficina)
        {
            var lista = await  _personaRepository.GetAllPersonaByIdOficinaAsync(ideOficina);

            return _mapper.Map<List<PersonaResponse>>(lista);
        }

        public async Task<PersonaResponse> GetByIdAsync(int id)
        {
            var entidad = await _personaRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<PersonaResponse>(entidad);

        }

        public async Task<PersonaResponse> AddAsync(PersonaRequest entidadRequest)
        {
            var entidad = _mapper.Map<PersonaEntity>(entidadRequest);

            await _personaRepository.AddAsync(entidad);

            return _mapper.Map<PersonaResponse>(entidad);
        }

        public async Task<PersonaResponse> UpdateAsync(int id, PersonaRequest entidadRequest)
        {
            var entidad = await _personaRepository.GetByIdAsync(id);
            if (entidad == null) return new PersonaResponse{};
            
            entidad.txtNombres = entidadRequest.txtNombres;
            entidad.txtApellidos = entidadRequest.txtApellidos;
            entidad.ideOficina = entidadRequest.ideOficina;

            await _personaRepository.UpdateAsync(entidad);

            return _mapper.Map<PersonaResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _personaRepository.DeleteAsync(id);
        }
    }
}