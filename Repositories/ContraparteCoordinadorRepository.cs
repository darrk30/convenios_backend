using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class ContraparteCoordinadorRepository : IContraparteCoordinadorRepository
    {
        private readonly ApplicationDbContext _context;

        public ContraparteCoordinadorRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ContraparteCoordinadorEntity> AsQueryable()
        {
            return _context.ContraparteCoordinadorEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ContraparteCoordinadorEntity>> GetAllContraparteCoordinadorByIdConvenioAsync(int ideConvenio)
        {
            return await _context.ContraparteCoordinadorEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1 && x.contraparte.ideEstado == 1).Include(x => x.tipoCoordinador).Include(x => x.contraparte).ThenInclude(x => x.institucion).OrderBy(p => p.ideContraparteCoordinador).ToListAsync();
        }
        public async Task<IEnumerable<ContraparteCoordinadorEntity>> GetAllAsync()
        {
            return await _context.ContraparteCoordinadorEntity.OrderBy(p => p.ideContraparteCoordinador).ToListAsync();
        }

        public async Task<ContraparteCoordinadorEntity> GetByIdAsync(int id)
        {
            return await _context.ContraparteCoordinadorEntity.FindAsync(id);
        }

        public async Task<ContraparteCoordinadorEntity> AddAsync(ContraparteCoordinadorEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.ContraparteCoordinadorEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ContraparteCoordinadorEntity> UpdateAsync(ContraparteCoordinadorEntity entidad)
        {
            _context.ContraparteCoordinadorEntity.Update(entidad);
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
            var contraparteCoordinadores = (await GetAllContraparteCoordinadorByIdConvenioAsync(ideConvenio)).ToList();
            contraparteCoordinadores.ForEach((c) => c.ideEstado = 0);

            _context.ContraparteCoordinadorEntity.UpdateRange(contraparteCoordinadores);
            await _context.SaveChangesAsync();
        }
    }
}
