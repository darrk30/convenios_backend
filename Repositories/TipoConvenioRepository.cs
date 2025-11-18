using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class TipoConvenioRepository : ITipoConvenioRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoConvenioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<TipoConvenioEntity> AsQueryable()
        {
            return _context.TipoConvenioEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<TipoConvenioEntity>> GetAllAsync()
        {
            return await _context.TipoConvenioEntity.OrderBy(p => p.ideTipoConvenio).ToListAsync();
        }

        public async Task<TipoConvenioEntity> GetByIdAsync(int id)
        {
            return await _context.TipoConvenioEntity.FindAsync(id);
        }

        public async Task<TipoConvenioEntity> AddAsync(TipoConvenioEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.TipoConvenioEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<TipoConvenioEntity> UpdateAsync(TipoConvenioEntity entidad)
        {
            _context.TipoConvenioEntity.Update(entidad);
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
