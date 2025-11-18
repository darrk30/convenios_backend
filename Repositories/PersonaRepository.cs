using wsConvenios.Entities;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class PersonaRepository : IPersonaRepository
    {
        private readonly ApplicationDbContext _context;

        public PersonaRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public IQueryable<PersonaEntity> AsQueryable()
        {
            return _context.PersonaEntity.AsQueryable(); // Retorna la consulta sin ejecutarla
        }

        public async Task<IEnumerable<PersonaEntity>> GetAllPersonaByIdOficinaAsync(int ideOficina)
        {
            return await _context.PersonaEntity.Where(x => x.ideOficina == ideOficina).OrderBy(p => p.idePersona).ToListAsync();
        }

        public async Task<IEnumerable<PersonaEntity>> GetAllAsync()
        {
            return await _context.PersonaEntity.OrderBy(p => p.idePersona).ToListAsync();
        }

        public async Task<PersonaEntity> GetByIdAsync(int id)
        {
            return await _context.PersonaEntity.FindAsync(id);
        }

        public async Task<PersonaEntity> GetByEmailItpAsync(string email)
        {
            return await _context.PersonaEntity.Where((p)=> p.txtEmailItp == email).FirstOrDefaultAsync();
        }

        public async Task<PersonaEntity> AddAsync(PersonaEntity entidad)
        {
            await _context.PersonaEntity.AddAsync(entidad);
            await _context.SaveChangesAsync();
            return entidad;
        }

        public async Task<PersonaEntity> UpdateAsync(PersonaEntity entidad)
        {
            _context.PersonaEntity.Update(entidad);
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
