using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class ContraparteRepository : IContraparteRepository
    {
        private readonly ApplicationDbContext _context;

        public ContraparteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ContraparteEntity> AsQueryable()
        {
            return _context.ContraparteEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ContraparteEntity>> GetAllContraparteByIdConvenioAsync(int ideConvenio)
        {
            return await _context.ContraparteEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).Include(x => x.institucion).OrderBy(p => p.ideContraparte).ToListAsync();
        }
        public async Task<IEnumerable<ContraparteEntity>> GetAllAsync()
        {
            return await _context.ContraparteEntity.OrderBy(p => p.ideContraparte).ToListAsync();
        }

        public async Task<ContraparteEntity> GetByIdAsync(int id)
        {
            return await _context.ContraparteEntity.FindAsync(id);
        }

        public async Task<ContraparteEntity> AddAsync(ContraparteEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.ContraparteEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ContraparteEntity> UpdateAsync(ContraparteEntity entidad)
        {
            _context.ContraparteEntity.Update(entidad);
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
        public async Task DeleteByIdConvenioAsync(int ideConvenio)
        {
            var contrapartes = (await GetAllContraparteByIdConvenioAsync(ideConvenio)).ToList();
            contrapartes.ForEach((c) => c.ideEstado = 0);

            _context.ContraparteEntity.UpdateRange(contrapartes);
            await _context.SaveChangesAsync();
        }
    }
}
