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
using System.Linq;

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
        private readonly ICoordinadorExternoDA _coordinadorExternoDA;
        private readonly IPaisDA _paisDA;


        public AcuerdoService(AcuerdosContext acuerdosContext, IAcuerdoDA acuerdoDA, IModalidadConvenioDA modalidadConvenioDA, IProponenteDA proponenteDA, ICoordinadorProponenteDA coordinadorProponenteDA, IIntegrante_X_AcuerdoDA integrante_X_AcuerdoDA, IAporteDA aporteDA, ICoordinadorExternoDA coordinadorExternoDA, IPaisDA paisDA)
        {
            _acuerdosContext = acuerdosContext;
            _acuerdoDA = acuerdoDA;
            _modalidadConvenioDA = modalidadConvenioDA;
            _proponenteDA = proponenteDA;
            _coordinadorProponenteDA = coordinadorProponenteDA;
            _integrante_X_AcuerdoDA = integrante_X_AcuerdoDA;
            _aporteDA = aporteDA;
            _coordinadorExternoDA = coordinadorExternoDA;
            _paisDA = paisDA;
        }

        public async Task<AcuerdoResponse?> getAcuerdoById(int acuerdoId)
        {
            var acuerdo = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdo is null)
            {
                return null;
            }
            var contrapartes = await _acuerdoDA.getListaContrapartes(_acuerdosContext, acuerdo);

            var paises = new string?[contrapartes.Count];
            for (int i = 0; i < contrapartes.Count; i++)
            {
                paises[i] = await _paisDA.getPaisNombreById(_acuerdosContext, contrapartes[i].paisId);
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
                objetivos = acuerdo.objetivos, 
                contrapartes = contrapartes.Select((contraparte, i) => (contraparte is null) ? null : new ContraparteComboResponse
                {
                    id = contraparte.id,
                    nombre = contraparte.nombre,
                    pais = paises[i]
                }).ToList()
            };
        }

        public async Task<List<int>> getYearsComboByTipoAcuerdoId(int tipoAcuerdoId)
        {
            return await _acuerdoDA.getYearsInicioByTipoAcuerdoId(_acuerdosContext, tipoAcuerdoId);
        }

        public async Task<PaginacionResponse<AcuerdoResponse>> getListaAcuerdos(ConveniosQueryParams queryParams, int tipoAcuerdoId)
        {
            DateTime? fechaInicioToLookFor = (queryParams.year is not null) ? Helper.getFirstDateTimeOfYear((int)queryParams.year) : null;
            DateTime? fechaFinToLookFor = (queryParams.year is not null) ? Helper.getLastDateTimeOfYear((int)queryParams.year) : null;

            var totalNumberOfAcuerdos = await _acuerdoDA.getNumberOfFilteredAcuerdosByTipoAcuerdoId(_acuerdosContext, tipoAcuerdoId, queryParams, fechaInicioToLookFor, fechaFinToLookFor);

            var pagination = new Pagination(queryParams, totalNumberOfAcuerdos);


            var acuerdos = await _acuerdoDA.getListaAcuerdosByTipoAcuerdoId(_acuerdosContext, tipoAcuerdoId, queryParams, fechaInicioToLookFor, fechaFinToLookFor, pagination.numberRecordsToSkip, pagination.sizeToTake);


            var contrapartesForAllAcuerdos = await _acuerdoDA.getListaContrapartes(_acuerdosContext, acuerdos);

            var paisesForAllContrapartes = new List<List<string?>>(acuerdos.Count);
            for (int i = 0; i < contrapartesForAllAcuerdos.Count; i++)
            {
                var contrapartes = contrapartesForAllAcuerdos[i];
                var paises = new List<string?>(contrapartes.Count);
                for (int j = 0; j < contrapartes.Count; j++)
                {
                    var pais = await _paisDA.getPaisNombreById(_acuerdosContext, contrapartes[j].paisId);
                    paises.Add(pais);
                }
                paisesForAllContrapartes.Add(paises);
            }

            var acuerdosResponse = acuerdos.Zip(contrapartesForAllAcuerdos, paisesForAllContrapartes)
                                    .Select((group)=>                                   
                                    new AcuerdoResponse
                                    {
                                        id = group.First.id,
                                        modalidadConvenioId = group.First.modalidadConvenioId,
                                        nombre = group.First.nombre,
                                        fechaSubscripcion = group.First.fechaSubscripcion,
                                        fechaInicio = group.First.fechaInicio,
                                        renovacionAutomatica = group.First.renovacionAutomatica,
                                        vigenciaMeses = group.First.vigenciaMeses,
                                        estadoAcuerdoId = group.First.estadoAcuerdoId,
                                        ejecutorItpId = group.First.ejecutorItpId,
                                        requierePlanTrabajo = group.First.requierePlanTrabajo,
                                        fechaFin = group.First.fechaFin,
                                        fechaInicioRenovacion = group.First.fechaInicioRenovacion,
                                        fechaFinRenovacion = group.First.fechaFinRenovacion,
                                        observacion = group.First.observacion,
                                        objetivos = group.First.objetivos,
                                        contrapartes = group.Second?.Select((contraparte, i)=> (contraparte is null)? null:new ContraparteComboResponse
                                        {
                                            id = contraparte.id,
                                            nombre = contraparte.nombre,
                                            pais = group.Third[i]
                                        }).ToList()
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
        public async Task actualizarDatosAcuerdos(int acuerdoId, DatosITPRequest convenioRequest)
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
        public async Task<DatosITPResponse?> getDatosAcuerdosById(int acuerdoId)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdoExistente is null)
            {
                throw new EntidadBuscadaNoExisteException("convenio");
            }

            var proponentes = await _proponenteDA.getProponentesByAcuerdoId(_acuerdosContext, acuerdoId);
            var coordinadores = await _coordinadorProponenteDA.getCoordinadoresProponentesByAcuerdoId(_acuerdosContext, acuerdoId);

            var proponentesResponses = (from proponente in proponentes
                                        join coordinador in coordinadores
                                        on proponente.id equals coordinador.proponenteId
                                        select new
                                        {
                                            proponente, coordinador
                                        })
                                        .GroupBy((group) => group.proponente.oficinaId, (group) => group.coordinador, 
                                        (oficinaId, coordinadores) =>
                                        {
                                            var coordinadoresList = coordinadores.ToList();
                                            return new ProponenteResponse
                                            {
                                                oficinaId = oficinaId,
                                                coordinadorTitularId = coordinadoresList[0].personaId,
                                                coordinadorAlternoId = (coordinadoresList.Count > 1) ? coordinadoresList[1].personaId : null,
                                            };
                                        }
                                         
                                        ).ToList();

            return new DatosITPResponse
            {
                ejecutorItpId = acuerdoExistente.ejecutorItpId,
                aporteMonetario = acuerdoExistente.aporteMonetario,
                aporteNoMonetario = acuerdoExistente.aporteNoMonetario,
                proponentes = proponentesResponses
            };
        }

        public async Task actualizarProponentesAcuerdo(int acuerdoId, List<ProponenteRequest> proponentesRequest)
        {
            var acuerdoExistente = await _acuerdoDA.getAcuerdoById(_acuerdosContext, acuerdoId);

            if (acuerdoExistente is null)
            {
                throw new EntidadBuscadaNoExisteException("convenio");
            }

            //Deleting all the relationships before creating newer ones
            await _coordinadorProponenteDA.eliminarCoordinadoresProponentesByAcuerdoId(_acuerdosContext, acuerdoId);
            await _proponenteDA.eliminarProponentesByAcuerdoId(_acuerdosContext, acuerdoId);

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
        public async Task<ContrapartesResponse?> getDatosContrapartesAcuerdosById(int acuerdoId)
        {
            var integrantes_X_Acuerdo = await _integrante_X_AcuerdoDA.getIntegrantesXAcuerdoByAcuerdoId(_acuerdosContext, acuerdoId);
            var aportes = await _aporteDA.getAportesByAcuerdoId(_acuerdosContext, acuerdoId);

            return null;
        }
        public async Task actualizarContrapartesAcuerdo(int acuerdoId, ContrapartesRequest contrapartesRequest)
        {
            //Deleting records before creating new ones
            await _aporteDA.eliminarAportesByAcuerdoId(_acuerdosContext, acuerdoId);
            await _coordinadorExternoDA.eliminarCoordinadoresExternosByAcuerdoId(_acuerdosContext, acuerdoId);
            await _integrante_X_AcuerdoDA.eliminarIntegrante_X_AcuerdoByAcuerdoId(_acuerdosContext, acuerdoId);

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

            contrapartesRequest.coordinadores.ForEach((coordinador) =>
            {
                var query = (from integrante_X_acuerdo in integrantes_X_acuerdos
                             join institucion in _acuerdosContext.institucion
                             on integrante_X_acuerdo.integranteId equals institucion.integranteId
                             where institucion.id == coordinador.institucionId
                             && integrante_X_acuerdo.acuerdoId == acuerdoId
                             select integrante_X_acuerdo).FirstOrDefault();
                coordinador.institucionId = (int) query?.id;
            });

            var coordinadores = (from coordinador in contrapartesRequest.coordinadores
                                select new CoordinadorExternoBE
                                {
                                    integrante_X_acuerdoId = coordinador.institucionId,
                                    nombre = coordinador.nombre,
                                    cargo = coordinador.cargo,
                                    tipoCoordinadorExternoId = coordinador.tipoCoordinadorExternoId,
                                    correo = coordinador.correo,
                                    valido = true,
                                    fechaRegistro = DateTime.Now,
                                    usuarioRegistradorId = 1
                                }).ToList();
            await _coordinadorExternoDA.guardar(_acuerdosContext, coordinadores);
        }

    }
}
