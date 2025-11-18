using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class ResultadoRepository : IResultadoRepository
    {
        private readonly ApplicationDbContext _context;

        public ResultadoRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<ResultadoEntity> AsQueryable()
        {
            return _context.ResultadoEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<ResultadoEntity>> GetAllResultadoByIdConvenioAsync(int ideConvenio)
        {
            return await _context.ResultadoEntity.Where(x => x.ideConvenio == ideConvenio && x.ideEstado == 1).OrderBy(p => p.ideResultado).ToListAsync();
        }

        public async Task<IEnumerable<ResultadoEntity>> GetAllAsync()
        {
            return await _context.ResultadoEntity.OrderBy(p => p.ideResultado).ToListAsync();
        }

        public async Task<ResultadoEntity> GetByIdAsync(int id)
        {
            return await _context.ResultadoEntity.FindAsync(id);
        }

        public async Task<ResultadoEntity> AddAsync(ResultadoEntity entidad)
        {
            entidad.ideEstado = 1;
            await _context.ResultadoEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<ResultadoEntity> UpdateAsync(ResultadoEntity entidad)
        {
            _context.ResultadoEntity.Update(entidad);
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
