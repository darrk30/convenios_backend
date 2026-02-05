using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Models;
using System.Linq;
using Google.Protobuf.WellKnownTypes;
using wsConvenios.Services;
using System.Security.Claims;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using wsConvenios.Help;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace wsConvenios.Repositories
{
    public class ConvenioRepository : IConvenioRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserPrincipalService _userPrincipalService;

        public ConvenioRepository(ApplicationDbContext context, IUserPrincipalService userPrincipalService)
        {
            _context = context;
            _userPrincipalService = userPrincipalService;
        }

        public IQueryable<ConvenioEntity> AsQueryable()
        {
            return _context.ConvenioEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ConvenioComboResponse>> GetComboAsync(ConvenioQuery? request = null)
        {
            var query = _context.ConvenioEntity
                        .Where(x => x.ideEstado == 1)
                        .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1))
                            .ThenInclude(o => o.organoEjecutor)
                        .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1))
                            .ThenInclude(o => o.personaTitular)
                        .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1))
                            .ThenInclude(o => o.personaAlterno)
                        .AsQueryable();

            if (request is null)
            {
                return await query.OrderBy(p => p.txtConvenio)
                .Select(c => new ConvenioComboResponse
                {
                    ideConvenio = c.ideConvenio,
                    txtConvenio = c.txtConvenio ?? ""
                }).ToListAsync();
            }

            if (request.ideEstadoConvenio is not null)
            {
                query = query.Where(c => c.ideEstadoConvenio == request.ideEstadoConvenio);
            }

            if (request.planTrabajo is not null)
            {
                query = query.Where(x => x.bitPlanTrabajo == request.planTrabajo);
            }

            if (request.filtrarPorCoordinador == true)
            {
                var user = _userPrincipalService.GetCurrentUser();
                
                if (user.IsInRole("CONVENIOS_ROL_SUPERVISOR"))
                {
                    return new List<ConvenioComboResponse>();
                }

                if (user.IsInRole("CONVENIOS_ROL_COORDINADOR") && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
                {
                    Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

                    query = query.Where((c) => (c.oficinasProponentes != null) &&
                                                        c.oficinasProponentes
                                                        .AsEnumerable()
                                                        .Any((o) => (o.ideCoordinadorTitular == personaId)
                                                        || (o.ideCoordinadorAlterno == personaId)
                                                        )
                                       );
                }
            }

            return await query.OrderBy(p => p.txtConvenio)
            .Select(c => new ConvenioComboResponse
            {
                ideConvenio = c.ideConvenio,
                txtConvenio = c.txtConvenio ?? ""
            }).ToListAsync();
        }

        public async Task<IEnumerable<ConvenioEntity>> GetAllAsync(ConvenioQuery? request = null)
        {
            var convenios = await _context.ConvenioEntity
                                .Where(x => x.ideEstado == 1)
                                .Include(x => x.tipoConvenio)
                                .Include(x => x.modalidadConvenio)
                                .Include(x => x.estadoConvenio)
                                .Include(x => x.archivos.Where(a => a.ideEstado == 1 && a.ideTipoDocumento == 1))
                                .Include(x => x.contrapartes.Where(c => c.ideEstado == 1))
                                    .ThenInclude(c => c.institucion)
                                        .ThenInclude(i => i.pais)
                                .Include(x => x.contrapartes.Where(c => c.ideEstado == 1))
                                    .ThenInclude(c => c.institucion)
                                        .ThenInclude(i => i.tipoInstitucion)
                                .Include(x => x.contrapartes.Where(c => c.ideEstado == 1))
                                    .ThenInclude(c => c.institucion)
                                        .ThenInclude(i => i.sectorInstitucion)
                                .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1))
                                    .ThenInclude(o => o.organoEjecutor)
                                .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1))
                                    .ThenInclude(o => o.personaTitular)
                               .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1))
                                    .ThenInclude(o => o.personaAlterno)
                                .Include(x => x.expedientes.Where(e => e.ideEstado == 1))
                                .OrderByDescending(p => p.fecInicio).ThenBy(p => p.txtConvenio)
                                .ToListAsync();

            if (request is not null)
            {
                if (request.ideEstadoConvenio is not null)
                {
                    convenios = convenios.Where(c => c.ideEstadoConvenio == request.ideEstadoConvenio).ToList();
                }

                if (request.planTrabajo is not null)
                {
                    convenios = convenios.Where(x => x.bitPlanTrabajo == request.planTrabajo).ToList();
                }

                if (request.filtrarPorCoordinador == true)
                {
                    var user = _userPrincipalService.GetCurrentUser();
                    if (user.IsInRole("CONVENIOS_ROL_SUPERVISOR"))
                    {
                        convenios = new List<ConvenioEntity>();
                    }
                    if (user.IsInRole("CONVENIOS_ROL_COORDINADOR") && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
                    {
                        Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

                        convenios = convenios.Where((c) => (c.oficinasProponentes is not null) &&
                                                            c.oficinasProponentes
                                                            .AsEnumerable()
                                                            .Any((o) => (o.ideCoordinadorTitular == personaId)
                                                            || (o.ideCoordinadorAlterno == personaId)
                                                            )
                                              ).ToList();
                    }
                }
            }
                        
            // Ordenar archivos en memoria
            foreach (var convenio in convenios)
            {
                convenio.archivos = convenio.archivos
                .OrderByDescending(a => a.ideArchivo)
                .ToList();

                var fecEmision = convenio.expedientes.OrderBy(e => e.fecEmision).Select(e => e.fecEmision).FirstOrDefault();

                if (convenio.ideEstadoConvenio == EstadosConvenios.CANCELADO)
                {
                    convenio.diasTranscurridos = "CANCELADO";
                }
                else if ((fecEmision is null) || (convenio.ideEstadoConvenio != EstadosConvenios.ENGESTION))
                {
                    convenio.diasTranscurridos = "NO APLICA";
                }
                else
                {
                    convenio.diasTranscurridos = Convert.ToInt32((DateTime.Now - fecEmision)?.TotalDays).ToString();
                }
            }

            return convenios;

            // var convenios = await _context.ConvenioEntity
            //                     .Where(x => x.ideEstado == 1)
            //                     .Select(x => new ConvenioEntity
            //                     {
            //                         ideConvenio = x.ideConvenio,
            //                         txtConvenio = x.txtConvenio,
            //                         // otras propiedades necesarias...
            //                         archivos = x.archivos
            //                             .Where(a => a.ideEstado == 1 && a.ideTipoDocumento == 1)
            //                             .OrderByDescending(a => a.ideArchivo)
            //                             .Take(1)
            //                             .ToList(), // ← ToList para mantener tipo List<Archivo>
                                    
            //                         // otras relaciones si las necesitas...
            //                         modalidadConvenio = x.modalidadConvenio,
            //                         estadoConvenio = x.estadoConvenio,
            //                         contrapartes = x.contrapartes
            //                             .Where(c => c.ideEstado == 1)
            //                             .ToList(),
            //                         oficinasProponentes = x.oficinasProponentes
            //                             .Where(o => o.ideEstado == 1)
            //                             .ToList()
            //                     })
            //                     .OrderBy(x => x.ideConvenio)
            //                     .ToListAsync();
            // return convenios;

            // return await _context.ConvenioEntity
            //                 .Where(x => x.ideEstado == 1)
            //                     .Include(x => x.modalidadConvenio)
            //                     .Include(x => x.estadoConvenio)
            //                     .Include(x => x.archivos.Where(a => a.ideEstado == 1 && a.ideTipoDocumento == 1))
            //                     //.Include(x => x.organoEjecutor)
            //                     .Include(x => x.contrapartes.Where(c => c.ideEstado == 1))
            //                         .ThenInclude(c => c.institucion)
            //                             .ThenInclude(x => x.pais)
            //                     .Include(x => x.oficinasProponentes.Where(o => o.ideEstado == 1)) // aquí incluyes la colección
            //                         .ThenInclude(o => o.organoEjecutor)
            //                 .OrderBy(p => p.ideConvenio).ToListAsync();
        }

        private async Task<IEnumerable<int>> GetFilteredConveniosIds(ReportingQuery filter)
        {
            var keywords = (filter.txtBusquedaGeneral ?? "").ToLower().Trim().Split(" ").Where((k) => k != "");

            var conveniosQuery = _context.ConvenioEntity
                            .Include(c => c.tipoConvenio)
                            .Include(c => c.estadoConvenio)
                            .Include(c => c.contrapartes)
                                .ThenInclude(cont => cont.institucion)
                                    .ThenInclude(i => i.pais)
                            .Include(c => c.contrapartes)
                                .ThenInclude(cont => cont.institucion)
                                    .ThenInclude(i => i.tipoInstitucion)
                            .Include(c => c.contrapartes)
                                .ThenInclude(cont => cont.institucion)
                                    .ThenInclude(i => i.sectorInstitucion)
                            .Include(c => c.contrapartes)
                                .ThenInclude(cont => cont.coordinadores)
                                    .ThenInclude(coord => coord.tipoCoordinador)
                            .Include(c => c.oficinasProponentes)
                                .ThenInclude(o => o.organoEjecutor)
                            .Include(c => c.oficinasProponentes)
                                .ThenInclude(o => o.personaTitular)
                            .Include(c => c.oficinasProponentes)
                                .ThenInclude(o => o.personaAlterno)
                            .Include(c => c.evaluacionesAnuales)
                            .Include(c => c.evaluacionesAnualesPlanTrabajo)
                            .Where(c =>
                                c.ideEstado == 1 &&
                                ((filter.ideEstadoConvenio == null) ||
                                c.ideEstadoConvenio == filter.ideEstadoConvenio)
                                && ((filter.ideTipoConvenio == null) ||
                                (c.ideTipoConvenio.HasValue && filter.ideTipoConvenio.Contains(c.ideTipoConvenio.Value)))
                                && ((filter.ideAnio == null) ||
                                (c.fecInicio.HasValue && filter.ideAnio.Contains(c.fecInicio.Value.Year)))
                            )
                            .Where(c => (filter.idePais == null) ||
                                (
                                (c.contrapartes != null) &&
                                c.contrapartes.Any((con) => filter.idePais.Contains(con.institucion.idePais ?? 0))
                                )
                            )
                            .Where(c => (filter.ideContraparte == null) ||
                                (
                                (c.contrapartes != null) &&
                                c.contrapartes.Any((con) => filter.ideContraparte.Contains(con.ideContraparte))
                                )
                            )
                            .Where(c => (filter.ideOrganoEjecutor == null) ||
                                (
                                (c.oficinasProponentes != null) &&
                                c.oficinasProponentes.Any((o) => filter.ideOrganoEjecutor.Contains(o.ideOficinaProponente))
                                )
                            );

            foreach (var k in keywords)
            {
                conveniosQuery = conveniosQuery
                                 .Where(c =>
                                    c.tipoConvenio.txtTipoConvenio.ToLower().Contains(k) ||
                                    c.txtConvenio.ToLower().Contains(k) ||
                                    ((c.txtObjetivoConvenio != null) && c.txtObjetivoConvenio.ToLower().Contains(k)) ||
                                    ((c.txtObservacion != null) && c.txtObservacion.ToLower().Contains(k)) ||
                                    ((c.txtObjetivoGeneralPlanTrabajo != null) && c.txtObjetivoGeneralPlanTrabajo.ToLower().Contains(k)) ||
                                    c.estadoConvenio.txtEstadoConvenio.ToLower().Contains(k) ||
                                    c.contrapartes.Any(contr =>
                                        contr.institucion.pais.txtPais.ToLower().Contains(k) ||
                                        contr.institucion.txtInstitucion.ToLower().Contains(k) ||
                                        contr.institucion.tipoInstitucion.txtTipoInstitucion.ToLower().Contains(k) ||
                                        contr.institucion.sectorInstitucion.txtSectorInstitucion.ToLower().Contains(k) ||
                                        (contr.institucion.numIdentificadorFiscal != null &&
                                        contr.institucion.numIdentificadorFiscal.ToLower().Contains(k) ||
                                        contr.coordinadores.Any(coord =>
                                            coord.tipoCoordinador.txtTipoCoordinador.ToLower().Contains(k) ||
                                            coord.txtNombres.ToLower().Contains(k) ||
                                            coord.txtCargo.ToLower().Contains(k) ||
                                            (coord.txtCorreoElectronico != null && coord.txtCorreoElectronico.ToLower().Contains(k))
                                            )
                                        )
                                    ) ||
                                    c.oficinasProponentes.Any(o =>
                                        o.organoEjecutor.txtOficina.ToLower().Contains(k) ||
                                        o.organoEjecutor.txtCodigoOficina.ToLower().Contains(k) ||
                                        o.personaTitular.txtNombres.ToLower().Contains(k) ||
                                        o.personaTitular.txtApellidos.ToLower().Contains(k) ||
                                        (o.personaTitular.txtEmailItp != null && o.personaTitular.txtEmailItp.ToLower().Contains(k)) ||
                                        o.personaAlterno.txtNombres.ToLower().Contains(k) ||
                                        o.personaAlterno.txtApellidos.ToLower().Contains(k) ||
                                        (o.personaAlterno.txtEmailItp != null && o.personaAlterno.txtEmailItp.ToLower().Contains(k))
                                    ) ||
                                    c.evaluacionesAnuales.Any(e =>
                                        e.txtActividadEjecutada.ToLower().Contains(k) ||
                                        e.txtActividadProgramada.ToLower().Contains(k) ||
                                        e.txtProblemaPresentado.ToLower().Contains(k) ||
                                        e.txtPrincipalLogro.ToLower().Contains(k) ||
                                        e.txtLeccionAprendida.ToLower().Contains(k) ||
                                        e.txtActividadEspecifica.ToLower().Contains(k)
                                    ) ||
                                    c.evaluacionesAnualesPlanTrabajo.Any(e =>
                                        e.txtInformacionPlanTrabajo.ToLower().Contains(k)
                                    )
                                 );
            }

            var conveniosIds = await conveniosQuery.Select(c => c.ideConvenio).ToListAsync();
            return conveniosIds;
        }

        public async Task<IEnumerable<VwReporteResumenEnGestionEntity>> GetAllEnGestionToResumenAsync(ReportingQuery filterData)
        {
            var conveniosIds = await GetFilteredConveniosIds(filterData);

            var convenios = await _context.VwReporteResumenEnGestionEntity
                        .OrderBy(p => p.ideConvenio)
                        .ToListAsync();

            return convenios.Where(r => conveniosIds != null && conveniosIds.Contains(r.ideConvenio.Value));

        }

        public async Task<IEnumerable<VwReporteResumenEntity>> GetAllExportToResumenAsync(ReportingQuery filterData)
        {
            var conveniosIds = await GetFilteredConveniosIds(filterData);

            var convenios = await _context.VwReporteResumenEntity
                        .OrderBy(p => p.ideConvenio)
                        .ToListAsync();

            return convenios.Where(r => conveniosIds != null && conveniosIds.Contains(r.ideConvenio.Value));

        }

        public async Task<IEnumerable<VwReporteDetalladoEntity>> GetAllExportToDetalladoAsync(ReportingQuery filterData)
        {
            var conveniosIds = await GetFilteredConveniosIds(filterData);

            var convenios = await _context.VwReporteDetalladoEntity
                            .OrderBy(p => p.ideConvenio)
                            .ToListAsync();
            return convenios.Where(r => conveniosIds != null && conveniosIds.Contains(r.ideConvenio));
        }

        public async Task<ConvenioEntity> GetByUuidAsync(Guid uuid)
        {
            return await _context.ConvenioEntity.Where(x => x.uuid == uuid && x.ideEstado == 1).FirstOrDefaultAsync();
        }

        public async Task<ConvenioEntity> GetByIdAsync(int id)
        {
            return await _context.ConvenioEntity.FindAsync(id);
        }

        public async Task<ConvenioEntity> AddAsync(ConvenioEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.ConvenioEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ConvenioEntity> UpdateAsync(ConvenioEntity entidad)
        {
            _context.ConvenioEntity.Update(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task DeleteAsync(int id)
        {
            var entidad = await GetByIdAsync(id);
            if (entidad != null)
            {
                entidad.ideEstado = 0;
                await UpdateAsync(entidad);
            }
        }
    }
}
