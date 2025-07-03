using wsConvenios.Entitys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Models;
using System.Linq;
using Google.Protobuf.WellKnownTypes;
using wsConvenios.Services;
using System.Security.Claims;

namespace wsConvenios.Repositorys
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

        public async Task<IEnumerable<ConvenioEntity>> GetAllAsync()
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
                                .OrderBy(p => p.ideConvenio)
                                .ToListAsync();

            var user = _userPrincipalService.GetCurrentUser();
            if (user.IsInRole("CONVENIOS_ROL_COORDINADOR") && !user.IsInRole("CONVENIOS_ROL_SUPERVISOR") && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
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

            // Ordenar archivos en memoria
            foreach (var convenio in convenios)
            {
                convenio.archivos = convenio.archivos
                    .OrderByDescending(a => a.ideArchivo)
                    .ToList();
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

        private async Task<IEnumerable<int>> GetConveniosIds(ReportingQuery filterData)
        {
            var allConvenios = await _context.ConvenioEntity
                                    .Include(c => c.contrapartes)
                                        .ThenInclude(cont=>cont.institucion)
                                    .Include(c => c.oficinasProponentes)
                                    .ToListAsync();

            var conveniosIds = allConvenios
                                .Where(c =>
                                    c.ideEstado == 1 &&
                                    ((filterData.ideEstadoConvenio == null) ||
                                    c.ideEstadoConvenio == filterData.ideEstadoConvenio)
                                    && ((filterData.ideTipoConvenio == null) ||
                                    (c.ideTipoConvenio.HasValue && filterData.ideTipoConvenio.Contains(c.ideTipoConvenio.Value)))
                                    && ((filterData.ideAnio == null) ||
                                    (c.fecInicio.HasValue && filterData.ideAnio.Contains(c.fecInicio.Value.Year)))
                                )
                                .Where(c => (filterData.idePais == null) ||
                                    (
                                    (c.contrapartes != null) &&
                                    c.contrapartes.Any((con) => filterData.idePais.Contains(con.institucion.idePais??0))
                                    )
                                )                                
                                .Where(c => (filterData.ideContraparte == null) ||
                                    (
                                    (c.contrapartes != null) &&
                                    c.contrapartes.Any((con) => filterData.ideContraparte.Contains(con.ideContraparte))
                                    )
                                )
                                .Where(c => (filterData.ideOrganoEjecutor == null) ||
                                    (
                                    (c.oficinasProponentes != null) &&
                                    c.oficinasProponentes.Any((o) => filterData.ideOrganoEjecutor.Contains(o.ideOficinaProponente))
                                    )
                                )
                                .Select((c) => c.ideConvenio).ToList();
            return conveniosIds;
        }

        public async Task<IEnumerable<VwReporteResumenEntity>> GetAllExportToResumenAsync(ReportingQuery filterData)
        {
            var conveniosIds = await GetConveniosIds(filterData);

            var convenios = await _context.VwReporteResumenEntity
                        .OrderBy(p => p.ideConvenio)
                        .ToListAsync();

            return convenios.Where(r => conveniosIds != null && conveniosIds.Contains(r.ideConvenio.Value));

        }

        public async Task<IEnumerable<VwReporteDetalladoEntity>> GetAllExportToDetalladoAsync(ReportingQuery filterData)
        {
            var conveniosIds = await GetConveniosIds(filterData);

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
