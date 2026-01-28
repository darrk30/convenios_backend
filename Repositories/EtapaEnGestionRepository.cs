using Microsoft.EntityFrameworkCore;
using wsConvenios.Context;
using wsConvenios.Entities;

namespace wsConvenios.Repositories
{
    public class EtapaEnGestionRepository : IEtapaEnGestionRepository
    {
        private readonly ApplicationDbContext _context;

        public EtapaEnGestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<EtapaEnGestionEntity>> GetAllAsync()
        {
            return await _context.EtapaEnGestionEntity.Where(e => e.ideEstado == 1).OrderBy(p => p.orden).ToListAsync();
        }
    }
}
