using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class OficinaRepository : IOficinaRepository
    {
        private readonly ApplicationDbContext _context;

        public OficinaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<OficinaEntity> AsQueryable()
        {
            return _context.OficinaEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<OficinaEntity>> GetAllAsync()
        {
            return await _context.OficinaEntity.OrderBy(p => p.ideOficina).ToListAsync();
        }

        public async Task<OficinaEntity> GetByIdAsync(int id)
        {
            return await _context.OficinaEntity.FindAsync(id);
        }

        public async Task<OficinaEntity> AddAsync(OficinaEntity entidad)
        {
            await _context.OficinaEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<OficinaEntity> UpdateAsync(OficinaEntity entidad)
        {
            _context.OficinaEntity.Update(entidad);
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
