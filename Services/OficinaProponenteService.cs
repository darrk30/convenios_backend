
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;
using static Org.BouncyCastle.Math.EC.ECCurve;
using wsConvenios.Help;


namespace wsConvenios.Services
{
    public class OficinaProponenteService : IOficinaProponenteService
    {
        private readonly IOficinaProponenteRepository _oficinaProponenteRepository;
        private readonly IPersonaRepository _personaRepository;
        private readonly IKeycloakUserRepository _keycloakUserRepository;
        private readonly IConfiguration _config;
        private readonly IMapper _mapper;
        public OficinaProponenteService(
            IOficinaProponenteRepository oficinaProponenteRepository,
            IPersonaRepository personaRepository,
            IKeycloakUserRepository keycloakUserRepository,
            IConfiguration config,
            IMapper mapper
        )
        {
            _config = config;
            _mapper = mapper;
            _oficinaProponenteRepository = oficinaProponenteRepository;
            _personaRepository = personaRepository;
            _keycloakUserRepository = keycloakUserRepository;
        }

        public async Task<IEnumerable<OficinaProponenteResponse>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _oficinaProponenteRepository.GetAllByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<OficinaProponenteResponse>>(lista);
        }

        public async Task<IEnumerable<OficinaProponenteResponse>> GetAllAsync()
        {
            var lista = await _oficinaProponenteRepository.GetAllAsync();

            return _mapper.Map<List<OficinaProponenteResponse>>(lista);
        }

        public async Task<OficinaProponenteResponse> GetByIdAsync(int id)
        {
            var entidad = await _oficinaProponenteRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<OficinaProponenteResponse>(entidad);

        }
        
        public async Task<OficinaProponenteResponse> AddAsync(OficinaProponenteRequest entidadRequest)
        {
            var entidad = _mapper.Map<OficinaProponenteEntity>(entidadRequest);            

            await _oficinaProponenteRepository.AddAsync(entidad);

            await AssignClientRoleToCoordinadorAsync(entidadRequest.ideCoordinadorTitular);
            await AssignClientRoleToCoordinadorAsync(entidadRequest.ideCoordinadorAlterno);

            return _mapper.Map<OficinaProponenteResponse>(entidad);
        }

        public async Task<OficinaProponenteResponse> UpdateAsync(int id, OficinaProponenteRequest entidadRequest)
        {
            var entidad = await _oficinaProponenteRepository.GetByIdAsync(id);
            if (entidad == null) return new OficinaProponenteResponse{};

            if (entidad.ideCoordinadorTitular is not null)
            {
                var oficinasProponentesMismoCoordinador = await _oficinaProponenteRepository.GetByCoordinadorIdAsync(entidad.ideCoordinadorTitular ?? 0);

                if (oficinasProponentesMismoCoordinador != null && oficinasProponentesMismoCoordinador.Count() == 1)
                {
                    await RemoveClientRoleFromCoordinadorAsync(entidad.ideCoordinadorTitular);
                }
            }

            if (entidad.ideCoordinadorAlterno is not null)
            {
                var oficinasProponentesMismoCoordinador = await _oficinaProponenteRepository.GetByCoordinadorIdAsync(entidad.ideCoordinadorAlterno ?? 0);

                if (oficinasProponentesMismoCoordinador != null && oficinasProponentesMismoCoordinador.Count() == 1)
                {
                    await RemoveClientRoleFromCoordinadorAsync(entidad.ideCoordinadorAlterno);
                }
            }

            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.ideOficina = entidadRequest.ideOficina;
            entidad.ideCoordinadorTitular = entidadRequest.ideCoordinadorTitular;
            entidad.ideCoordinadorAlterno = entidadRequest.ideCoordinadorAlterno;
            entidad.numAporteMonetario = entidadRequest.numAporteMonetario;
            entidad.numAporteNoMonetario = entidadRequest.numAporteNoMonetario;
            
            await _oficinaProponenteRepository.UpdateAsync(entidad);

            await AssignClientRoleToCoordinadorAsync(entidad.ideCoordinadorTitular);
            await AssignClientRoleToCoordinadorAsync(entidad.ideCoordinadorAlterno);

            return _mapper.Map<OficinaProponenteResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {            
            var oficinaProponente = await _oficinaProponenteRepository.GetByIdAsync(id);

            if (oficinaProponente.ideCoordinadorTitular is not null)
            {
                var oficinasProponentesMismoCoordinador = await _oficinaProponenteRepository.GetByCoordinadorIdAsync(oficinaProponente.ideCoordinadorTitular ?? 0);

                if (oficinasProponentesMismoCoordinador != null && oficinasProponentesMismoCoordinador.Count() == 1)
                {
                    await RemoveClientRoleFromCoordinadorAsync(oficinaProponente.ideCoordinadorTitular);
                }
            }

            if (oficinaProponente.ideCoordinadorAlterno is not null)
            {
                var oficinasProponentesMismoCoordinador = await _oficinaProponenteRepository.GetByCoordinadorIdAsync(oficinaProponente.ideCoordinadorAlterno ?? 0);

                if (oficinasProponentesMismoCoordinador != null && oficinasProponentesMismoCoordinador.Count() == 1)
                {
                    await RemoveClientRoleFromCoordinadorAsync(oficinaProponente.ideCoordinadorAlterno);
                }
            }

            await _oficinaProponenteRepository.DeleteAsync(id);
        }

        private async Task AssignClientRoleToCoordinadorAsync(int? ideCoordinador)
        {
            var clientId = _config["Sso:ClientId"];

            if (ideCoordinador is not null)
            {
                var coordinador = await _personaRepository.GetByIdAsync(ideCoordinador ?? 0);
                if ((coordinador is not null) && (coordinador.txtEmailItp is not null))
                {
                    var usuarioAD = coordinador.txtEmailItp.Substring(0, coordinador.txtEmailItp.Length - "@itp.gob.pe".Length);
                    await _keycloakUserRepository.AssignClientRoleAsync(usuarioAD, clientId, RolesConvenios.COORDINADOR);
                }
            }
        }

        private async Task RemoveClientRoleFromCoordinadorAsync(int? ideCoordinador)
        {
            var clientId = _config["Sso:ClientId"];

            if (ideCoordinador is not null)
            {
                var coordinador = await _personaRepository.GetByIdAsync(ideCoordinador ?? 0);
                if ((coordinador is not null) && (coordinador.txtEmailItp is not null))
                {
                    var usuarioAD = coordinador.txtEmailItp.Substring(0, coordinador.txtEmailItp.Length - "@itp.gob.pe".Length);
                    await _keycloakUserRepository.RemoveClientRoleAsync(usuarioAD, clientId, RolesConvenios.COORDINADOR);
                }
            }
        }
    }
}