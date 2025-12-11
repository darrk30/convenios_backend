using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Models;

namespace wsConvenios.Repositories
{
    public class ExpedienteRepository : IExpedienteRepository
    {
        private readonly ApplicationDbContext _context;

        public ExpedienteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ExpedienteEntity> AsQueryable()
        {
            return _context.ExpedienteEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ExpedienteEntity>> GetAllExpedienteByIdConvenioAsync(int ideConvenio)
        {
            return await _context.ExpedienteEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).OrderByDescending(p => p.fecEmision).ThenBy(p => p.txtNumeroDocumento).ToListAsync();
        }
        public async Task<IEnumerable<ExpedienteEntity>> GetAllAsync()
        {
            return await _context.ExpedienteEntity.OrderBy(p => p.ideExpediente).ToListAsync();
        }

        public async Task<ExpedienteEntity> GetByIdAsync(int id)
        {
            return await _context.ExpedienteEntity.FindAsync(id);
        }

        public async Task<ExpedienteEntity> AddAsync(ExpedienteEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.ExpedienteEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ExpedienteEntity> UpdateAsync(ExpedienteEntity entidad)
        {
            _context.ExpedienteEntity.Update(entidad);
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
            var Expedientes = (await GetAllExpedienteByIdConvenioAsync(ideConvenio)).ToList();
            Expedientes.ForEach((c) => c.ideEstado = 0);

            _context.ExpedienteEntity.UpdateRange(Expedientes);
            await _context.SaveChangesAsync();
        }
    }
}
