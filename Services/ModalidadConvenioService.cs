
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ModalidadConvenioService : IModalidadConvenioService
    {
        private readonly IModalidadConvenioRepository _modalidadConvenioRepository;
        private readonly IMapper _mapper;
        public ModalidadConvenioService(
            IModalidadConvenioRepository modalidadConvenioRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _modalidadConvenioRepository = modalidadConvenioRepository;
        }

        public async Task<IEnumerable<ModalidadConvenioResponse>> GetAllAsync()
        {
            var lista = await  _modalidadConvenioRepository.GetAllAsync();

            return _mapper.Map<List<ModalidadConvenioResponse>>(lista);
        }

        public async Task<ModalidadConvenioResponse> GetByIdAsync(int id)
        {
            var entidad = await _modalidadConvenioRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<ModalidadConvenioResponse>(entidad);

        }

        public async Task<ModalidadConvenioResponse> AddAsync(ModalidadConvenioRequest entidadRequest)
        {
            var entidad = _mapper.Map<ModalidadConvenioEntity>(entidadRequest);

            await _modalidadConvenioRepository.AddAsync(entidad);

            return _mapper.Map<ModalidadConvenioResponse>(entidad);
        }

        public async Task<ModalidadConvenioResponse> UpdateAsync(int id, ModalidadConvenioRequest entidadRequest)
        {
            var entidad = await _modalidadConvenioRepository.GetByIdAsync(id);
            if (entidad == null) return new ModalidadConvenioResponse{};
            
            entidad.txtCodigoModalidadConvenio = entidadRequest.txtCodigoModalidadConvenio;
            entidad.txtModalidadConvenio = entidadRequest.txtModalidadConvenio;

            await _modalidadConvenioRepository.UpdateAsync(entidad);

            return _mapper.Map<ModalidadConvenioResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _modalidadConvenioRepository.DeleteAsync(id);
        }
    }
}