using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class SectorInstitucionRepository : ISectorInstitucionRepository
    {
        private readonly ApplicationDbContext _context;

        public SectorInstitucionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<SectorInstitucionEntity> AsQueryable()
        {
            return _context.SectorInstitucionEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<SectorInstitucionEntity>> GetAllAsync()
        {
            return await _context.SectorInstitucionEntity.OrderBy(p => p.ideSectorInstitucion).ToListAsync();
        }

        public async Task<SectorInstitucionEntity> GetByIdAsync(int id)
        {
            return await _context.SectorInstitucionEntity.FindAsync(id);
        }

        public async Task<SectorInstitucionEntity> AddAsync(SectorInstitucionEntity entidad)
        {
            await _context.SectorInstitucionEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<SectorInstitucionEntity> UpdateAsync(SectorInstitucionEntity entidad)
        {
            _context.SectorInstitucionEntity.Update(entidad);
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
