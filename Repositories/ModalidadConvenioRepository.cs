using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class ModalidadConvenioRepository : IModalidadConvenioRepository
    {
        private readonly ApplicationDbContext _context;

        public ModalidadConvenioRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ModalidadConvenioEntity> AsQueryable()
        {
            return _context.ModalidadConvenioEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ModalidadConvenioEntity>> GetAllAsync()
        {
            return await _context.ModalidadConvenioEntity.OrderBy(p => p.ideModalidadConvenio).ToListAsync();
        }

        public async Task<ModalidadConvenioEntity> GetByIdAsync(int id)
        {
            return await _context.ModalidadConvenioEntity.FindAsync(id);
        }

        public async Task<ModalidadConvenioEntity> AddAsync(ModalidadConvenioEntity entidad)
        {
            await _context.ModalidadConvenioEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ModalidadConvenioEntity> UpdateAsync(ModalidadConvenioEntity entidad)
        {
            _context.ModalidadConvenioEntity.Update(entidad);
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
