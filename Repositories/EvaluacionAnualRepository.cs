using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Services;
using System.Security.Claims;
using wsConvenios.Models;

namespace wsConvenios.Repositories
{
    public class EvaluacionAnualRepository : IEvaluacionAnualRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserPrincipalService _userPrincipalService;

        public EvaluacionAnualRepository(ApplicationDbContext context, IUserPrincipalService userPrincipalService)
        {
            _context = context;
            _userPrincipalService = userPrincipalService;
        }

       

        public IQueryable<EvaluacionAnualEntity> AsQueryable()
        {
            return _context.EvaluacionAnualEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            return await _context.EvaluacionAnualEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).OrderBy(p => p.ideEvaluacionAnual).ToListAsync();
        }
        
        public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllAsync()
        {
            var evaluaciones = await _context.EvaluacionAnualEntity
                                     .Where(x => x.ideEstado == 1 )
                                     .Include(x => x.convenio)
                                        .ThenInclude(c => c.oficinasProponentes)
                                     .OrderBy(p => p.ideEvaluacionAnual)
                                     .ToListAsync();

            var user = _userPrincipalService.GetCurrentUser();
            if (user.IsInRole("CONVENIOS_ROL_COORDINADOR") && !user.IsInRole("CONVENIOS_ROL_SUPERVISOR") && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
            {
                Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

                evaluaciones = evaluaciones.Where((e) => (e.convenio is not null) &&
                                                    (e.convenio.oficinasProponentes is not null) &&
                                                    e.convenio.oficinasProponentes
                                                    .AsEnumerable()
                                                    .Any((o) => (o.ideCoordinadorTitular == personaId)
                                                    || (o.ideCoordinadorAlterno == personaId)
                                                    )
                                            ).ToList();
            }
            return evaluaciones;
        }


   

        public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllByTipoEvaluacionAsync(int tipoEvaluacion = 1)
        {
            //tipoEvaluacion: 1: Anual, 2: Mensual
            var evaluaciones = await _context.EvaluacionAnualEntity
                                     .Where(x => x.ideEstado == 1 && x.bitMensual == (tipoEvaluacion == 2 ? true : false) )
                                     .Include(x => x.convenio)
                                        .ThenInclude(c => c.oficinasProponentes)
                                     .OrderBy(p => p.ideEvaluacionAnual)
                                     .ToListAsync();

            var user = _userPrincipalService.GetCurrentUser();
            if (user.IsInRole("CONVENIOS_ROL_COORDINADOR") && !user.IsInRole("CONVENIOS_ROL_SUPERVISOR") && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
            {
                Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

                evaluaciones = evaluaciones.Where((e) => (e.convenio is not null) &&
                                                    (e.convenio.oficinasProponentes is not null) &&
                                                    e.convenio.oficinasProponentes
                                                    .AsEnumerable()
                                                    .Any((o) => (o.ideCoordinadorTitular == personaId)
                                                    || (o.ideCoordinadorAlterno == personaId)
                                                    )
                                            ).ToList();
            }
            return evaluaciones;
        }

        public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllEvaluacionMensualAsync(string anio)
        {
            var user = _userPrincipalService.GetCurrentUser();
            Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

            var query = _context.EvaluacionAnualEntity
                .Where(x =>
                    x.ideEstado == 1 &&
                    x.bitMensual == true &&
                    x.txtAnio == anio)
                .Include(x => x.convenio)
                    .ThenInclude(c => c.oficinasProponentes)
                .AsQueryable();

            if (user.IsInRole("CONVENIOS_ROL_COORDINADOR")
                && !user.IsInRole("CONVENIOS_ROL_SUPERVISOR")
                && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.oficinasProponentes.Any(o =>
                        o.ideCoordinadorTitular == personaId ||
                        o.ideCoordinadorAlterno == personaId));
            }

            var evaluaciones = await query.ToListAsync();

            return evaluaciones;
        }

        public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllEvaluacionMensualAsync(string? anio, int? ideConvenio, int? ideOficinaProponente, int? ideContraparte)
        {
            var user = _userPrincipalService.GetCurrentUser();
            Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

            var query = _context.EvaluacionAnualEntity
                .Where(x =>
                    x.ideEstado == 1 &&
                    x.bitMensual == true &&
                    x.txtAnio == anio)
                .Include(x => x.convenio)
                    .ThenInclude(c => c.oficinasProponentes)
                .Include(x => x.convenio)
                    .ThenInclude(c => c.contrapartes)
                .AsQueryable();

            
            if (ideConvenio > 0)
            {
                query = query.Where(e =>
                    e.ideConvenio == ideConvenio);
            }

            if (ideOficinaProponente > 0)
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.oficinasProponentes.Any(o =>
                        o.ideOficinaProponente == ideOficinaProponente));
            }

            if (ideContraparte > 0)
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.contrapartes.Any(c =>
                        c.ideContraparte == ideContraparte));
            }

            if (user.IsInRole("CONVENIOS_ROL_COORDINADOR")
                && !user.IsInRole("CONVENIOS_ROL_SUPERVISOR")
                && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.oficinasProponentes.Any(o =>
                        o.ideCoordinadorTitular == personaId ||
                        o.ideCoordinadorAlterno == personaId));
            }

            var evaluaciones = await query.ToListAsync();

            return evaluaciones;
        }

        public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllFilteredAsync(int tipoEvaluacion, string? anio, IEnumerable<int>? ideTipoConvenio,
            int? ideEstadoConvenio, IEnumerable<int>? ideOficinaProponente, IEnumerable<int>? ideContraparte, IEnumerable<int>? idePais, int? ideConvenio)
        {
            var user = _userPrincipalService.GetCurrentUser();
            Int32.TryParse(user.FindFirstValue("personaId"), out int personaId);

            var query = _context.EvaluacionAnualEntity
                .Where(x =>
                    x.ideEstado == 1 &&
                    x.bitMensual == (tipoEvaluacion==1?false:true) &&
                    x.txtAnio == anio)
                //.Include(x => x.convenio)
                //    .ThenInclude(c => c.oficinasProponentes)
                .Include(x => x.convenio)
                    .ThenInclude(c => c.oficinasProponentes)
                .Include(x => x.convenio)
                    .ThenInclude(c => c.contrapartes)
                .AsQueryable();


            //if (ideTipoConvenio > 0)
            //{
            //    query = query.Where(e =>
            //        e.convenio != null &&
            //        e.convenio.ideTipoConvenio == ideTipoConvenio);
            //}
            if (ideTipoConvenio?.Any() == true)
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.ideTipoConvenio.HasValue &&
                    ideTipoConvenio.Contains(e.convenio.ideTipoConvenio.Value));
            }

            if (ideEstadoConvenio > 0)
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.ideEstadoConvenio == ideEstadoConvenio);
            }

            //if (ideOficinaProponente > 0)
            //{
            //    query = query.Where(e =>
            //        e.convenio != null &&
            //        e.convenio.oficinasProponentes.Any(o =>
            //            o.ideOficinaProponente == ideOficinaProponente));
            //}

            if (ideOficinaProponente != null && ideOficinaProponente.Any())
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.oficinasProponentes.Any(o =>
                    o.ideOficina.HasValue &&
                        //ideOficinaProponente.Contains(o.ideOficinaProponente)));
                        ideOficinaProponente.Contains(o.ideOficina.Value)));
            }

            //if (ideContraparte > 0)
            //{
            //    query = query.Where(e =>
            //        e.convenio != null &&
            //        e.convenio.contrapartes.Any(c =>
            //            c.ideContraparte == ideContraparte));
            //}

            //if (ideContraparte != null && ideContraparte.Any())
            //{
            //    query = query.Where(e =>
            //        e.convenio != null &&
            //        e.convenio.contrapartes.Any(c =>
            //            c.ideContraparte == ideContraparte));
            //}
            if (ideContraparte?.Any() == true)
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.contrapartes.Any(c =>
                        ideContraparte.Contains(c.ideContraparte)));
            }

            //if (idePais > 0)
            //{
            //    query = query.Where(e =>
            //     e.convenio != null &&
            //            e.convenio.contrapartes.Any(cp =>
            //                cp.institucion != null &&
            //                cp.institucion.idePais== idePais));
            //}

            if (idePais != null && idePais.Any())
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.contrapartes.Any(cp =>
                        cp.institucion != null &&
                        cp.institucion.idePais.HasValue &&
                        idePais.Contains(cp.institucion.idePais.Value)));
            }


            if (ideConvenio > 0)
            {
                query = query.Where(e =>
                    e.ideConvenio == ideConvenio);
            }

            if (user.IsInRole("CONVENIOS_ROL_COORDINADOR")
                && !user.IsInRole("CONVENIOS_ROL_SUPERVISOR")
                && !user.IsInRole("CONVENIOS_ROL_ADMINISTRADOR"))
            {
                query = query.Where(e =>
                    e.convenio != null &&
                    e.convenio.oficinasProponentes.Any(o =>
                        o.ideCoordinadorTitular == personaId ||
                        o.ideCoordinadorAlterno == personaId));
            }

            var evaluaciones = await query.ToListAsync();

            return evaluaciones;
        }


        //public async Task<IEnumerable<EvaluacionAnualEntity>> GetAllExportAsync(EvaluacionAnualReportingQuery filterData)
        //{
        //    return GetAllFilteredAsync(filterData.tipoReporte, filterData.ideAnio.ToString(), filterData.ideTipoConvenio, filterData.ideEstadoConvenio,
        //        filterData.ideOrganoEjecutor, filterData.ideContraparte, filterData.idePais, filterData.ideConvenio);
        //}

        public async Task<EvaluacionAnualEntity> GetByIdAsync(int id)
        {
            return await _context.EvaluacionAnualEntity.FindAsync(id);
        }

        public async Task<EvaluacionAnualEntity> AddAsync(EvaluacionAnualEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.EvaluacionAnualEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<EvaluacionAnualEntity> UpdateAsync(EvaluacionAnualEntity entidad)
        {
            _context.EvaluacionAnualEntity.Update(entidad);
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

        public async Task DeleteByIdConvenioAsync(int ideConvenio)
        {
            var evaluaciones = (await GetAllByIdConvenioAsync(ideConvenio)).ToList();
            evaluaciones.ForEach((ev) => ev.ideEstado = 0);

            _context.EvaluacionAnualEntity.UpdateRange(evaluaciones);
            await _context.SaveChangesAsync();
        }

    }
}
