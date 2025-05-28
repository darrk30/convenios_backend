using BL.Exceptions;
using DAL.Contexts;
using DAL.Interfaces;
using DTO.Request;
using DTO.Response;
using DTO;
using Entities;
using BL.Interfaces;

namespace BL.Services
{
    public class EstadoAcuerdoService: IEstadoAcuerdoService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IEstadoAcuerdoDA _estadoAcuerdoDA;

        public EstadoAcuerdoService(AcuerdosContext acuerdosContext, IEstadoAcuerdoDA estadoAcuerdoDA)
        {
            _acuerdosContext = acuerdosContext;
            _estadoAcuerdoDA = estadoAcuerdoDA;
        }

        public async Task<EstadoAcuerdoResponse?> getEstadoAcuerdoById(int estadoAcuerdoId)
        {
            var estadoAcuerdo = await _estadoAcuerdoDA.getEstadoAcuerdoById(_acuerdosContext, estadoAcuerdoId);

            if (estadoAcuerdo is null)
            {
                return null;
            }

            return new EstadoAcuerdoResponse
            {
                id = estadoAcuerdoId,
                nombre = estadoAcuerdo.nombre,
            };
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var estados = await _estadoAcuerdoDA.getAllEstadosAcuerdos(_acuerdosContext);
            var estadosResponse = (from estado in estados
                                    select new ComboResponse
                                    {
                                        id = estado.id,
                                        nombre = estado.nombre,
                                    }).ToList();

            return estadosResponse;
        }

        public async Task<PaginacionResponse<EstadoAcuerdoResponse>> getListaEstadosAcuerdos(BasicPaginationQueryParams queryParams)
        {
            var totalNumberOfEstadosAcuerdos = await _estadoAcuerdoDA.getNumberOfEstadoAcuerdos(_acuerdosContext);

            var pagination = new Pagination(queryParams, totalNumberOfEstadosAcuerdos);

            var estadosAcuerdos = await _estadoAcuerdoDA.getListaEstadoAcuerdos(_acuerdosContext, pagination.numberRecordsToSkip, pagination.sizeToTake);
            var estadosAcuerdosResponse = (from estado in estadosAcuerdos
                                           select new EstadoAcuerdoResponse
                                           {
                                                id = estado.id,
                                                nombre = estado.nombre,
                                            }).ToList();

            return new PaginacionResponse<EstadoAcuerdoResponse>(pagination, estadosAcuerdosResponse);
        }

        public async Task guardarNuevoEstadoAcuerdo(EstadoAcuerdoRequest estadoAcuerdoRequest)
        {
            var estadoAcuerdoExistente = await _estadoAcuerdoDA.getEstadoAcuerdoByNombre(_acuerdosContext, estadoAcuerdoRequest.nombre);

            if (estadoAcuerdoExistente is not null)
            {
                throw new EntidadBuscadaYaExisteException("estado de acuerdo");
            }

            await _estadoAcuerdoDA.guardarNuevoEstadoAcuerdo(_acuerdosContext, new EstadoAcuerdoBE
            {
                valido = true,
                nombre = estadoAcuerdoRequest.nombre,
                fechaRegistro = DateTime.Now,
                usuarioRegistradorId = 1
            });
        }

        public async Task actualizarEstadoAcuerdo(int estadoAcuerdoId, EstadoAcuerdoRequest estadoAcuerdoRequest)
        {
            var estadoAcuerdoExistente = await _estadoAcuerdoDA.getEstadoAcuerdoById(_acuerdosContext, estadoAcuerdoId);

            if ((estadoAcuerdoExistente is null) || !estadoAcuerdoExistente.valido)
            {
                throw new EntidadBuscadaNoExisteException("estado de acuerdo");
            }

            estadoAcuerdoExistente.nombre = estadoAcuerdoRequest.nombre;

            await _estadoAcuerdoDA.actualizarEstadoAcuerdo(_acuerdosContext, estadoAcuerdoExistente);
        }

        public async Task eliminarEstadoAcuerdo(int estadoAcuerdoId)
        {
            var estadoAcuerdoExistente = await _estadoAcuerdoDA.getEstadoAcuerdoById(_acuerdosContext, estadoAcuerdoId);

            if ((estadoAcuerdoExistente is null) || !estadoAcuerdoExistente.valido)
            {
                throw new EntidadBuscadaNoExisteException("modalidad de convenio");
            }

            estadoAcuerdoExistente.valido = false;

            await _estadoAcuerdoDA.actualizarEstadoAcuerdo(_acuerdosContext, estadoAcuerdoExistente);
        }
    }
}
