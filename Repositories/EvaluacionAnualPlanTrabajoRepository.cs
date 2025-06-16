using wsConvenios.Entitys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositorys
{
    public class EvaluacionAnualPlanTrabajoRepository : IEvaluacionAnualPlanTrabajoRepository
    {
        private readonly ApplicationDbContext _context;

        public EvaluacionAnualPlanTrabajoRepository(ApplicationDbContext context)
        {
            _context = context;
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
            return await _context.EvaluacionAnualPlanTrabajoEntity.Where(x => x.ideEstado == 1).Include(x => x.convenio).OrderBy(p => p.ideEvaluacionAnualPlanTrabajo).ToListAsync();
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
    }
}
