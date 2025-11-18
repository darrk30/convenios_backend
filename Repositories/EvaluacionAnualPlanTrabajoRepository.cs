using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Services;
using System.Security.Claims;

namespace wsConvenios.Repositories
{
    public class EvaluacionAnualPlanTrabajoRepository : IEvaluacionAnualPlanTrabajoRepository
    {
        private readonly ApplicationDbContext _context;
        private readonly IUserPrincipalService _userPrincipalService;

        public EvaluacionAnualPlanTrabajoRepository(ApplicationDbContext context, IUserPrincipalService userPrincipalService)
        {
            _context = context;
            _userPrincipalService = userPrincipalService;
        }

        public IQueryable<EvaluacionAnualPlanTrabajoEntity> AsQueryable()
        {
            return _context.EvaluacionAnualPlanTrabajoEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<EvaluacionAnualPlanTrabajoEntity>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            return await _context.EvaluacionAnualPlanTrabajoEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).OrderBy(p => p.ideEvaluacionAnualPlanTrabajo).ToListAsync();
        }

        public async Task<IEnumerable<EvaluacionAnualPlanTrabajoEntity>> GetAllAsync()
        {
            var evaluaciones = await _context.EvaluacionAnualPlanTrabajoEntity
                                     .Where(x => x.ideEstado == 1)
                                     .Include(x => x.convenio)
                                        .ThenInclude(c => c.oficinasProponentes)
                                     .OrderBy(p => p.ideEvaluacionAnualPlanTrabajo)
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

        public async Task<EvaluacionAnualPlanTrabajoEntity> GetByUuidAsync(Guid uuid)
        {
            return await _context.EvaluacionAnualPlanTrabajoEntity.Where(x => x.uuid == uuid && x.ideEstado == 1).FirstOrDefaultAsync();
        }

        public async Task<EvaluacionAnualPlanTrabajoEntity> GetByIdAsync(int id)
        {
            return await _context.EvaluacionAnualPlanTrabajoEntity.FindAsync(id);
        }

        public async Task<EvaluacionAnualPlanTrabajoEntity> AddAsync(EvaluacionAnualPlanTrabajoEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.EvaluacionAnualPlanTrabajoEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<EvaluacionAnualPlanTrabajoEntity> UpdateAsync(EvaluacionAnualPlanTrabajoEntity entidad)
        {
            _context.EvaluacionAnualPlanTrabajoEntity.Update(entidad);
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

            _context.EvaluacionAnualPlanTrabajoEntity.UpdateRange(evaluaciones);
            await _context.SaveChangesAsync();
        }
    }
}
