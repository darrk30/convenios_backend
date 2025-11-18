using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Services;
using System.Security.Claims;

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
                                     .Where(x => x.ideEstado == 1)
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
