using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class OficinaProponenteRepository : IOficinaProponenteRepository
    {
        private readonly ApplicationDbContext _context;

        public OficinaProponenteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<OficinaProponenteEntity> AsQueryable()
        {
            return _context.OficinaProponenteEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<OficinaProponenteEntity>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            return await _context.OficinaProponenteEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).Include(x => x.organoEjecutor).Include(x => x.personaTitular).Include(x => x.personaAlterno).OrderBy(p => p.ideOficinaProponente).ToListAsync();
        }

        public async Task<IEnumerable<OficinaProponenteEntity>> GetAllAsync()
        {
            return await _context.OficinaProponenteEntity.Where(x => x.ideEstado == 1).OrderBy(p => p.ideOficinaProponente).ToListAsync();
        }

        public async Task<OficinaProponenteEntity> GetByIdAsync(int id)
        {
            return await _context.OficinaProponenteEntity.FindAsync(id);
        }

        public async Task<OficinaProponenteEntity> AddAsync(OficinaProponenteEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.OficinaProponenteEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<OficinaProponenteEntity> UpdateAsync(OficinaProponenteEntity entidad)
        {
            _context.OficinaProponenteEntity.Update(entidad);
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
            var oficinasProponentes = (await GetAllByIdConvenioAsync(ideConvenio)).ToList();
            oficinasProponentes.ForEach((o) => o.ideEstado = 0);

            _context.OficinaProponenteEntity.UpdateRange(oficinasProponentes);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<OficinaProponenteEntity>> GetByCoordinadorIdAsync(int ideCoordinador)
        {
            return await _context.OficinaProponenteEntity.Where(x => x.ideEstado == 1 && (x.ideCoordinadorTitular == ideCoordinador || x.ideCoordinadorAlterno == ideCoordinador)).OrderBy(p => p.ideOficinaProponente).ToListAsync();
        }
    }
}
