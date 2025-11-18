using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class ArchivoRepository : IArchivoRepository
    {
        private readonly ApplicationDbContext _context;

        public ArchivoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ArchivoEntity> AsQueryable()
        {
            return _context.ArchivoEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ArchivoEntity>> GetAllResultadoByIdConvenioAsync(int ideConvenio)
        {
            return await _context.ArchivoEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).Include(x => x.tipoDocumento).OrderBy(p => p.ideArchivo).ToListAsync();
        }

        public async Task<IEnumerable<ArchivoEntity>> GetAllAsync()
        {
            return await _context.ArchivoEntity.OrderBy(p => p.ideArchivo).ToListAsync();
        }

        public async Task<ArchivoEntity> GetByUuidAsync(Guid uuid)
        {
            return await _context.ArchivoEntity.Where(x => x.uuid == uuid && x.ideEstado == 1).FirstOrDefaultAsync();
        }

        public async Task<ArchivoEntity> GetByIdAsync(int id)
        {
            return await _context.ArchivoEntity.FindAsync(id);
        }

        public async Task<ArchivoEntity> AddAsync(ArchivoEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.ArchivoEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ArchivoEntity> UpdateAsync(ArchivoEntity entidad)
        {
            _context.ArchivoEntity.Update(entidad);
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
            var archivos = (await GetAllResultadoByIdConvenioAsync(ideConvenio)).ToList();
            archivos.ForEach((a) => a.ideEstado = 0);

            _context.ArchivoEntity.UpdateRange(archivos);
            await _context.SaveChangesAsync();
        }
    }
}
