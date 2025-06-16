using wsConvenios.Entitys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositorys
{
    public class InstitucionRepository : IInstitucionRepository
    {
        private readonly ApplicationDbContext _context;

        public InstitucionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<InstitucionEntity> AsQueryable()
        {
            return _context.InstitucionEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<InstitucionEntity>> GetAllAsync()
        {
            return await _context.InstitucionEntity.OrderBy(p => p.ideInstitucion).ToListAsync();
        }

        public async Task<InstitucionEntity> GetByIdAsync(int id)
        {
            return await _context.InstitucionEntity.FindAsync(id);
        }

        public async Task<InstitucionEntity> AddAsync(InstitucionEntity entidad)
        {
            await _context.InstitucionEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<InstitucionEntity> UpdateAsync(InstitucionEntity entidad)
        {
            _context.InstitucionEntity.Update(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task DeleteAsync(int id)
        {
            var entidad = await GetByIdAsync(id);
            if (entidad != null)
            {
                entidad.ideEstado = 1;
                await UpdateAsync(entidad);
            }
        }
    }
}
