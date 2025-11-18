using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class TipoInstitucionRepository : ITipoInstitucionRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoInstitucionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<TipoInstitucionEntity> AsQueryable()
        {
            return _context.TipoInstitucionEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<TipoInstitucionEntity>> GetAllAsync()
        {
            return await _context.TipoInstitucionEntity.OrderBy(p => p.ideTipoInstitucion).ToListAsync();
        }

        public async Task<TipoInstitucionEntity> GetByIdAsync(int id)
        {
            return await _context.TipoInstitucionEntity.FindAsync(id);
        }

        public async Task<TipoInstitucionEntity> AddAsync(TipoInstitucionEntity entidad)
        {
            await _context.TipoInstitucionEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<TipoInstitucionEntity> UpdateAsync(TipoInstitucionEntity entidad)
        {
            _context.TipoInstitucionEntity.Update(entidad);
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
