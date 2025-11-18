using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class TipoDocumentoRepository : ITipoDocumentoRepository
    {
        private readonly ApplicationDbContext _context;

        public TipoDocumentoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<TipoDocumentoEntity> AsQueryable()
        {
            return _context.TipoDocumentoEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<TipoDocumentoEntity>> GetAllAsync()
        {
            return await _context.TipoDocumentoEntity.OrderBy(p => p.ideTipoDocumento).ToListAsync();
        }

        public async Task<TipoDocumentoEntity> GetByIdAsync(int id)
        {
            return await _context.TipoDocumentoEntity.FindAsync(id);
        }

        public async Task<TipoDocumentoEntity> AddAsync(TipoDocumentoEntity entidad)
        {
            await _context.TipoDocumentoEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<TipoDocumentoEntity> UpdateAsync(TipoDocumentoEntity entidad)
        {
            _context.TipoDocumentoEntity.Update(entidad);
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
