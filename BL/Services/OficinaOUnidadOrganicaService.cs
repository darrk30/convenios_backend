using DAL.Contexts;
using DAL.Interfaces;
using DTO.Request;
using DTO;
using DTO.Response;
using Entities;
using BL.Exceptions;
using BL.Interfaces;

namespace BL.Services
{
    public class OficinaOUnidadOrganicaService: IOficinaOUnidadOrganicaService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IOficinaOUnidadOrganicaDA _oficinaOUnidadOrganicaDA;

        public OficinaOUnidadOrganicaService(AcuerdosContext acuerdosContext, IOficinaOUnidadOrganicaDA oficinaOUnidadOrganicaDA)
        {
            _acuerdosContext = acuerdosContext;
            _oficinaOUnidadOrganicaDA = oficinaOUnidadOrganicaDA;
        }

        public async Task<OficinaOUnidadOrganicaResponse?> getOficinaById(int oficinaId)
        {
            var oficina = await _oficinaOUnidadOrganicaDA.getOficinaById(_acuerdosContext, oficinaId);

            if (oficina is null)
            {
                return null;
            }

            return new OficinaOUnidadOrganicaResponse
            {
                id = oficinaId,
                nombre = oficina.nombre,
                siglas = oficina.siglas
            };
        }

        public async Task<List<ComboResponse>> getCombo()
        {
            var oficinas = await _oficinaOUnidadOrganicaDA.getAllOficinas(_acuerdosContext);
            var oficinasResponse = (from oficina in oficinas
                                    select new ComboResponse
                                    {
                                        id = oficina.id,
                                        nombre = oficina.nombre,
                                    }).ToList();

            return oficinasResponse;
        }

        public async Task<PaginacionResponse<OficinaOUnidadOrganicaResponse>> getListaOficinas(BasicPaginationQueryParams queryParams)
        {
            var totalNumberOfOficinas = await _oficinaOUnidadOrganicaDA.getNumberOfOficinas(_acuerdosContext);

            var pagination = new Pagination(queryParams, totalNumberOfOficinas);

            var oficinas = await _oficinaOUnidadOrganicaDA.getListaOficinas(_acuerdosContext, pagination.numberRecordsToSkip, pagination.sizeToTake);
            var oficinasResponse = (from oficina in oficinas
                                    select new OficinaOUnidadOrganicaResponse
                                    {
                                        id = oficina.id,
                                        nombre = oficina.nombre,
                                        siglas = oficina.siglas
                                    }).ToList();

            return new PaginacionResponse<OficinaOUnidadOrganicaResponse>(pagination, oficinasResponse);
        }

        public async Task guardarNuevaOficina(OficinaRequest oficinaRequest)
        {
            var oficinaExistente = await _oficinaOUnidadOrganicaDA.getOficinaByNombre(_acuerdosContext, oficinaRequest.nombre);

            if (oficinaExistente is not null)
            {
                throw new EntidadBuscadaYaExisteException("oficina");
            }

            oficinaExistente = await _oficinaOUnidadOrganicaDA.getOficinaBySiglas(_acuerdosContext, oficinaRequest.siglas);

            if (oficinaExistente is not null)
            {
                throw new EntidadBuscadaYaExisteException("oficina");
            }

            await _oficinaOUnidadOrganicaDA.guardarNuevaOficina(_acuerdosContext, new OficinaOUnidadOrganicaBE
            {
                valido = true,
                nombre = oficinaRequest.nombre,
                siglas = oficinaRequest.siglas,
                fechaRegistro = DateTime.Now,
                usuarioRegistradorId = 1
            });
        }

        public async Task actualizarOficina(int oficinaId, OficinaRequest oficinaRequest)
        {
            var oficinaExistente = await _oficinaOUnidadOrganicaDA.getOficinaById(_acuerdosContext, oficinaId);

            if ((oficinaExistente is null) || !oficinaExistente.valido)
            {
                throw new EntidadBuscadaNoExisteException("oficina");
            }

            oficinaExistente.nombre = oficinaRequest.nombre;
            oficinaExistente.siglas = oficinaRequest.siglas;

            await _oficinaOUnidadOrganicaDA.actualizarOficina(_acuerdosContext, oficinaExistente);
        }

        public async Task eliminarOficina(int oficinaId)
        {
            var oficinaExistente = await _oficinaOUnidadOrganicaDA.getOficinaById(_acuerdosContext, oficinaId);

            if ((oficinaExistente is null) || !oficinaExistente.valido)
            {
                throw new EntidadBuscadaNoExisteException("oficina");
            }

            oficinaExistente.valido = false;

            await _oficinaOUnidadOrganicaDA.actualizarOficina(_acuerdosContext, oficinaExistente);
        }
    }
}
