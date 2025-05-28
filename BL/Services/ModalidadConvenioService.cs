using BL.Interfaces;
using DAL.Contexts;
using DAL.Interfaces;
using DTO.Request;
using DTO.Response;
using BL.Exceptions;
using Entities;
using DTO;
using DAL.Repositories;

namespace BL.Services
{
    public class ModalidadConvenioService: IModalidadConvenioService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IModalidadConvenioDA _modalidadConvenioDA;

        public ModalidadConvenioService(AcuerdosContext acuerdosContext, IModalidadConvenioDA modalidadConvenioDA)
        {
            _acuerdosContext = acuerdosContext;
            _modalidadConvenioDA = modalidadConvenioDA;
        }

        public async Task<ModalidadConvenioResponse?> getModalidadConvenioById(int modalidadConvenioId)
        {
            var modalidadConvenio = await _modalidadConvenioDA.getModalidadConvenioById(_acuerdosContext, modalidadConvenioId);

            if (modalidadConvenio is null)
            {
                return null;
            }

            return new ModalidadConvenioResponse
            {
                id = modalidadConvenioId,
                nombre = modalidadConvenio.nombre,
            };
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var modalidadesConvenios = await _modalidadConvenioDA.getAllModalidadesConvenio(_acuerdosContext);
            var modalidadesConveniosResponse = (from modalidadConvenio in modalidadesConvenios
                                               select new ComboResponse
                                               {
                                                   id = modalidadConvenio.id,
                                                   nombre = modalidadConvenio.nombre,
                                               }).ToList();

            return modalidadesConveniosResponse;
        }

        public async Task<PaginacionResponse<ModalidadConvenioResponse>> getListaModalidadesConvenio(BasicPaginationQueryParams queryParams)
        {
            var totalNumberOfModalidades = await _modalidadConvenioDA.getNumberOfModalidadesConvenio(_acuerdosContext);
            
            var pagination = new Pagination(queryParams, totalNumberOfModalidades);

            var modalidadesConvenio = await _modalidadConvenioDA.getListaModalidadesConvenio(_acuerdosContext, pagination.numberRecordsToSkip, pagination.sizeToTake);
            var modalidadesConvenioResponse = (from modalidad in modalidadesConvenio
                                            select new ModalidadConvenioResponse
                                            {
                                                id = modalidad.id,
                                                nombre = modalidad.nombre,
                                            }).ToList();

            return new PaginacionResponse<ModalidadConvenioResponse> (pagination, modalidadesConvenioResponse);
        }

        public async Task guardarNuevaModalidadConvenio(ModalidadConvenioRequest modalidadConvenioRequest)
        {
            var modalidadConvenioExistente = await _modalidadConvenioDA.getModalidadConvenioByNombre(_acuerdosContext, modalidadConvenioRequest.nombre);

            if (modalidadConvenioExistente is not null)
            {
                throw new EntidadBuscadaYaExisteException("modalidad de convenio");
            }

            await _modalidadConvenioDA.guardarNuevaModalidadConvenio(_acuerdosContext, new ModalidadConvenioBE
            {
                valido = true,
                nombre = modalidadConvenioRequest.nombre,
                fechaRegistro = DateTime.Now,
                usuarioRegistradorId = 1
            });
        }

        public async Task actualizarModalidadConvenio(int modalidadConvenioId, ModalidadConvenioRequest modalidadConvenioRequest)
        {
            var modalidadConvenioExistente = await _modalidadConvenioDA.getModalidadConvenioById(_acuerdosContext, modalidadConvenioId);

            if ((modalidadConvenioExistente is null) || !modalidadConvenioExistente.valido)
            {
                throw new EntidadBuscadaNoExisteException("modalidad de convenio");
            }

            modalidadConvenioExistente.nombre = modalidadConvenioRequest.nombre;

            await _modalidadConvenioDA.actualizarModalidadConvenio(_acuerdosContext, modalidadConvenioExistente);
        }

        public async Task eliminarModalidadConvenio(int modalidadConvenioId)
        {
            var modalidadConvenioExistente = await _modalidadConvenioDA.getModalidadConvenioById(_acuerdosContext, modalidadConvenioId);

            if ((modalidadConvenioExistente is null) || !modalidadConvenioExistente.valido)
            {
                throw new EntidadBuscadaNoExisteException("modalidad de convenio");
            }

            modalidadConvenioExistente.valido = false;

            await _modalidadConvenioDA.actualizarModalidadConvenio(_acuerdosContext, modalidadConvenioExistente);
        }
    }
}
