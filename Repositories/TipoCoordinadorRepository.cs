using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class TipoCoordinadorRepository : ITipoCoordinadorRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoCoordinadorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<TipoCoordinadorEntity> AsQueryable()
        {
            return _context.TipoCoordinadorEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<TipoCoordinadorEntity>> GetAllAsync()
        {
            return await _context.TipoCoordinadorEntity.OrderBy(p => p.ideTipoCoordinador).ToListAsync();
        }

        public async Task<TipoCoordinadorEntity> GetByIdAsync(int id)
        {
            return await _context.TipoCoordinadorEntity.FindAsync(id);
        }

        public async Task<TipoCoordinadorEntity> AddAsync(TipoCoordinadorEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.TipoCoordinadorEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<TipoCoordinadorEntity> UpdateAsync(TipoCoordinadorEntity entidad)
        {
            _context.TipoCoordinadorEntity.Update(entidad);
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
