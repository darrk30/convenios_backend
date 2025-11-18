using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class PaisRepository : IPaisRepository
    {
        private readonly ApplicationDbContext _context;

        public PaisRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<PaisEntity> AsQueryable()
        {
            return _context.PaisEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<PaisEntity>> GetAllAsync()
        {
            return await _context.PaisEntity.OrderBy(p => p.idePais).ToListAsync();
        }

        public async Task<PaisEntity> GetByIdAsync(int id)
        {
            return await _context.PaisEntity.FindAsync(id);
        }

        public async Task<PaisEntity> AddAsync(PaisEntity entidad)
        {
            await _context.PaisEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<PaisEntity> UpdateAsync(PaisEntity entidad)
        {
            _context.PaisEntity.Update(entidad);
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
