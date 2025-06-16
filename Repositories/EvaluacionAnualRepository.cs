using wsConvenios.Entitys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositorys
{
    public class EvaluacionAnualRepository : IEvaluacionAnualRepository
    {
        private readonly ApplicationDbContext _context;

        public EvaluacionAnualRepository(ApplicationDbContext context)
        {
            _context = context;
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
            return await _context.EvaluacionAnualEntity.Where(x => x.ideEstado == 1).Include(x => x.convenio).OrderBy(p => p.ideEvaluacionAnual).ToListAsync();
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
    }
}
