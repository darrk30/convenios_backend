using BL.Interfaces;
using DAL.Contexts;
using DAL.Interfaces;
using DTO.Request;
using DTO.Response;
using BL.Exceptions;
using Entities;
using DTO;
using Util;
using DAL.Repositories;
using System.ComponentModel.DataAnnotations.Schema;

namespace BL.Services
{
    public class AcuerdoService: IAcuerdoService
    {
        private readonly AcuerdosContext _acuerdosContext;
        private readonly IAcuerdoDA _acuerdoDA;
        private readonly IModalidadConvenioDA _modalidadConvenioDA;
        private readonly IProponenteDA _proponenteDA;
        private readonly ICoordinadorProponenteDA _coordinadorProponenteDA;
        private readonly IIntegrante_X_AcuerdoDA _integrante_X_AcuerdoDA;
        private readonly IAporteDA _aporteDA;

        public AcuerdoService(AcuerdosContext acuerdosContext, IAcuerdoDA acuerdoDA, IModalidadConvenioDA modalidadConvenioDA, IProponenteDA proponenteDA, ICoordinadorProponenteDA coordinadorProponenteDA, IIntegrante_X_AcuerdoDA integrante_X_AcuerdoDA, IAporteDA aporteDA)
        {
            _acuerdosContext = acuerdosContext;
            _acuerdoDA = acuerdoDA;
            _modalidadConvenioDA = modalidadConvenioDA;
            _proponenteDA = proponenteDA;
            _coordinadorProponenteDA = coordinadorProponenteDA;
            _integrante_X_AcuerdoDA = integrante_X_AcuerdoDA;
            _aporteDA = aporteDA;
        }

        public async Task<AcuerdoResponse?> getAcuerdoById(int acuerdoId)
        {
            var acuerdo = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdo is null)
            {
                return null;
            }

            return new AcuerdoResponse
            {
                id = acuerdo.id,
                modalidadConvenioId = acuerdo.modalidadConvenioId,
                nombre = acuerdo.nombre,
                fechaSubscripcion = acuerdo.fechaSubscripcion,
                fechaInicio = acuerdo.fechaInicio,
                renovacionAutomatica = acuerdo.renovacionAutomatica,
                vigenciaMeses = acuerdo.vigenciaMeses,
                estadoAcuerdoId = acuerdo.estadoAcuerdoId,
                ejecutorItpId = acuerdo.ejecutorItpId,
                requierePlanTrabajo = acuerdo.requierePlanTrabajo,
                fechaFin = acuerdo.fechaFin,
                fechaInicioRenovacion = acuerdo.fechaInicioRenovacion,
                fechaFinRenovacion = acuerdo.fechaFinRenovacion,
                observacion = acuerdo.observacion,
                objetivos = acuerdo.objetivos
            };
        }

        public async Task<List<int>> getYearsComboByTipoAcuerdoId(int tipoAcuerdoId)
        {
            return await _acuerdoDA.getYearsInicioByTipoAcuerdoId(_acuerdosContext, tipoAcuerdoId);
        }

        public async Task<PaginacionResponse<AcuerdoResponse>> getListaAcuerdos(ConveniosQueryParams queryParams, int tipoAcuerdoId)
        {
            var totalNumberOfAcuerdos= await _acuerdoDA.getNumberOfAcuerdosByTipoAcuerdoId(_acuerdosContext, tipoAcuerdoId);

            var pagination = new Pagination(queryParams, totalNumberOfAcuerdos);

            DateTime? fechaInicioToLookFor = (queryParams.year is not null) ? Helper.getFirstDateTimeOfYear((int)queryParams.year): null;
            DateTime? fechaFinToLookFor = (queryParams.year is not null) ? Helper.getLastDateTimeOfYear((int)queryParams.year): null;

            var acuerdos = await _acuerdoDA.getListaAcuerdosByTipoAcuerdoId(_acuerdosContext, tipoAcuerdoId, queryParams, fechaInicioToLookFor, fechaFinToLookFor, pagination.numberRecordsToSkip, pagination.sizeToTake);

            var acuerdosResponse = (from acuerdo in acuerdos
                                    select new AcuerdoResponse
                                    {
                                        id = acuerdo.id,
                                        modalidadConvenioId = acuerdo.modalidadConvenioId,
                                        nombre = acuerdo.nombre,
                                        fechaSubscripcion = acuerdo.fechaSubscripcion,
                                        fechaInicio = acuerdo.fechaInicio,
                                        renovacionAutomatica = acuerdo.renovacionAutomatica,
                                        vigenciaMeses = acuerdo.vigenciaMeses,
                                        estadoAcuerdoId = acuerdo.estadoAcuerdoId,
                                        ejecutorItpId = acuerdo.ejecutorItpId,
                                        requierePlanTrabajo = acuerdo.requierePlanTrabajo,
                                        fechaFin = acuerdo.fechaFin,
                                        fechaInicioRenovacion = acuerdo.fechaInicioRenovacion,
                                        fechaFinRenovacion = acuerdo.fechaFinRenovacion,
                                        observacion = acuerdo.observacion,
                                        objetivos = acuerdo.objetivos
                                    }).ToList();

            return new PaginacionResponse<AcuerdoResponse>(pagination, acuerdosResponse);
        }

        public async Task<int> guardarNuevoAcuerdo(AcuerdoRequest acuerdoRequest, int tipoAcuerdoId, string nombreEntidad)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoByNombre(_acuerdosContext, acuerdoRequest.nombre);

            if (acuerdoExistente is not null)
            {
                throw new EntidadBuscadaYaExisteException(nombreEntidad);
            }

            if ((acuerdoRequest.modalidadConvenioId <= 0) && (acuerdoRequest.nuevoNombreModalidadConvenio is not null) && (acuerdoRequest.nuevoNombreModalidadConvenio?.Length != 0))
            {
                var nuevaModalidadConvenio = await _modalidadConvenioDA.getModalidadConvenioByNombre(_acuerdosContext, acuerdoRequest.nuevoNombreModalidadConvenio);

                if (nuevaModalidadConvenio is null)
                {
                    nuevaModalidadConvenio = await _modalidadConvenioDA.guardarNuevaModalidadConvenio(_acuerdosContext, new ModalidadConvenioBE
                    {
                        valido = true,
                        fechaRegistro = DateTime.Now,
                        usuarioRegistradorId = 1,
                        nombre = acuerdoRequest.nuevoNombreModalidadConvenio
                    });
                }
                acuerdoRequest.modalidadConvenioId = nuevaModalidadConvenio.id;
            }

            var nuevoAcuerdo = await _acuerdoDA.guardarNuevoAcuerdo(_acuerdosContext, new AcuerdoBE
            {
                valido = true,
                fechaRegistro = DateTime.Now,
                usuarioRegistradorId = 1,
                tipoAcuerdoId = tipoAcuerdoId,
                modalidadConvenioId = acuerdoRequest.modalidadConvenioId,
                nombre = acuerdoRequest.nombre,
                fechaSubscripcion = acuerdoRequest.fechaSubscripcion,
                fechaInicio = acuerdoRequest.fechaInicio,
                vigenciaMeses = acuerdoRequest.vigenciaMeses,
                renovacionAutomatica = acuerdoRequest.renovacionAutomatica,
                estadoAcuerdoId = EstadosAcuerdos.NO_ESPECIFICA,
                requierePlanTrabajo = acuerdoRequest.requierePlanTrabajo,
                fechaInicioRenovacion = acuerdoRequest.fechaInicioRenovacion,
                fechaFinRenovacion = acuerdoRequest.fechaFinRenovacion,
                observacion = acuerdoRequest.observacion,
                objetivos = acuerdoRequest.objetivos
            });

            return nuevoAcuerdo.id;
        }

        public async Task actualizarAcuerdo(int acuerdoId, AcuerdoRequest acuerdoRequest, string nombreEntidad)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdoExistente is null)
            {
                throw new EntidadBuscadaNoExisteException(nombreEntidad);
            }

            acuerdoExistente.valido = true;
            acuerdoExistente.fechaRegistro = DateTime.Now;
            acuerdoExistente.usuarioRegistradorId = 1;
            acuerdoExistente.modalidadConvenioId = acuerdoRequest.modalidadConvenioId;
            acuerdoExistente.nombre = acuerdoRequest.nombre;
            acuerdoExistente.fechaSubscripcion = acuerdoRequest.fechaSubscripcion;
            acuerdoExistente.fechaInicio = acuerdoRequest.fechaInicio;
            acuerdoExistente.vigenciaMeses = acuerdoRequest.vigenciaMeses;
            acuerdoExistente.renovacionAutomatica = acuerdoRequest.renovacionAutomatica;
            acuerdoExistente.estadoAcuerdoId = EstadosAcuerdos.NO_ESPECIFICA;
            acuerdoExistente.requierePlanTrabajo = acuerdoRequest.requierePlanTrabajo;
            acuerdoExistente.fechaInicioRenovacion = acuerdoRequest.fechaInicioRenovacion;
            acuerdoExistente.fechaFinRenovacion = acuerdoRequest.fechaFinRenovacion;
            acuerdoExistente.observacion = acuerdoRequest.observacion;
            acuerdoExistente.objetivos = acuerdoRequest.objetivos;

            await _acuerdoDA.actualizarAcuerdo(_acuerdosContext, acuerdoExistente);
        }

        public async Task eliminarAcuerdo(int acuerdoId, string nombreEntidad)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdoExistente is null)
            {
                throw new EntidadBuscadaNoExisteException(nombreEntidad);
            }

            acuerdoExistente.valido = false;

            await _acuerdoDA.actualizarAcuerdo(_acuerdosContext, acuerdoExistente);
        }
        public async Task guardarDatosAcuerdos(int acuerdoId, DatosITPRequest convenioRequest)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdoExistente is null)
            {
                throw new EntidadBuscadaNoExisteException("convenio");
            }

            acuerdoExistente.ejecutorItpId = convenioRequest.ejecutorItp;
            acuerdoExistente.aporteMonetario = convenioRequest.aporteMonetario;
            acuerdoExistente.aporteNoMonetario = convenioRequest.aporteNoMonetario;
            await _acuerdoDA.actualizarAcuerdo(_acuerdosContext, acuerdoExistente);
        }
        public async Task guardarProponentesAcuerdo(int acuerdoId, List<ProponenteRequest> proponentesRequest)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdoExistente is null)
            {
                throw new EntidadBuscadaNoExisteException("convenio");
            }

            var proponentes = (from proponente in proponentesRequest
                         select new ProponenteBE
                         {
                             oficinaId = proponente.oficinaId,
                             acuerdoId = acuerdoId,
                             valido = true,
                             fechaRegistro = DateTime.Now,
                             usuarioRegistradorId = 1
                         }).ToList();

            proponentes = await _proponenteDA.guardarProponentes(_acuerdosContext, proponentes);

            for (int i = 0; i< proponentes.Count; i++)
            {
                var proponente = proponentes[i];

                var coordinadorTitular = new CoordinadorProponenteBE
                {
                    personaId = proponentesRequest[i].coordinadorTitularId,
                    tipoCoordinador = "TITULAR",
                    proponenteId = proponente.id,
                    valido = true,
                    fechaRegistro = DateTime.Now,
                    usuarioRegistradorId = 1
                };
                await _coordinadorProponenteDA.guardarCoordinadorProponente(_acuerdosContext, coordinadorTitular);
                if (proponentesRequest[i].coordinadorAlternoId is not null)
                {
                    var coordinadorAlterno = new CoordinadorProponenteBE
                    {
                        personaId = (int) proponentesRequest[i].coordinadorAlternoId,
                        tipoCoordinador = "TITULAR",
                        proponenteId = proponente.id,
                        valido = true,
                        fechaRegistro = DateTime.Now,
                        usuarioRegistradorId = 1
                    };
                    await _coordinadorProponenteDA.guardarCoordinadorProponente(_acuerdosContext, coordinadorAlterno);
                }

            }
        }
        public async Task guardarContrapartesAcuerdo(int acuerdoId, ContrapartesRequest contrapartesRequest)
        {
            var integrantes_X_acuerdos = (from contraparte in contrapartesRequest.contrapartes
                                         join institucion in _acuerdosContext.institucion
                                         on contraparte.institucionId equals institucion.id
                                         join integrante in _acuerdosContext.integrante
                                         on institucion.integranteId equals integrante.id
                                         select new Integrante_X_AcuerdoBE
                                         {
                                             integranteId = integrante.id,
                                             acuerdoId = acuerdoId,
                                             valido = true,
                                             fechaRegistro = DateTime.Now,
                                             usuarioRegistradorId = 1
                                         }).ToList();

            integrantes_X_acuerdos = await _integrante_X_AcuerdoDA.guardar(_acuerdosContext, integrantes_X_acuerdos);

            for (int i = 0; i < integrantes_X_acuerdos.Count; i++) {
                var aporte = new AporteBE
                {
                    aporteMonetario = contrapartesRequest.contrapartes[i].aporteMonetario,
                    aporteNoMonetario = contrapartesRequest.contrapartes[i].aporteNoMonetario,
                    integranteXAcuerdoId = integrantes_X_acuerdos[i].id,
                    valido = true,
                    fechaRegistro = DateTime.Now,
                    usuarioRegistradorId = 1
                };

                await _aporteDA.guardar(_acuerdosContext, aporte);
            }

            //var coordinadores = (from coordinador in contrapartesRequest.coordinadores
            //                              join institucion in _acuerdosContext.institucion
            //                              on contraparte.institucionId equals institucion.id
            //                              join integrante in _acuerdosContext.integrante
            //                              on institucion.integranteId equals integrante.id
            //                              select new Integrante_X_AcuerdoBE
            //                              {
            //                                  integranteId = integrante.id,
            //                                  nombre = acuerdoId,
            //                                  cargo
            //                                  tipoCoordinadorExternoId
            //                                  correo
            //                                  valido = true,
            //                                  fechaRegistro = DateTime.Now,
            //                                  usuarioRegistradorId = 1
            //                              }).ToList();

        }

    }
}
