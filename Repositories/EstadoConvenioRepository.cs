using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class EstadoConvenioRepository : IEstadoConvenioRepository
    {
        private readonly ApplicationDbContext _context;

        public EstadoConvenioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<EstadoConvenioEntity> AsQueryable()
        {
            return _context.EstadoConvenioEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<EstadoConvenioEntity>> GetAllAsync()
        {
            return await _context.EstadoConvenioEntity.OrderBy(p => p.ideEstadoConvenio).ToListAsync();
        }

        public async Task<EstadoConvenioEntity> GetByIdAsync(int id)
        {
            return await _context.EstadoConvenioEntity.FindAsync(id);
        }

        public async Task<EstadoConvenioEntity> AddAsync(EstadoConvenioEntity entidad)
        {
            await _context.EstadoConvenioEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<EstadoConvenioEntity> UpdateAsync(EstadoConvenioEntity entidad)
        {
            _context.EstadoConvenioEntity.Update(entidad);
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
