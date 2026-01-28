using wsConvenios.Context;
using wsConvenios.Entities;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Repositories
{
    public class ActividadEnGestionRepository : IActividadEnGestionRepository
    {
        private readonly ApplicationDbContext _context;

        public ActividadEnGestionRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ActividadEnGestionEntity>> GetAllByIdeEtapaEnGestionAsync(int ideEtapaEnGestion)
        {
            return await _context.EtapaEnGestionVsActividadEnGestionEntity.Where(e => (e.ideEstado == 1) && (e.ideEtapaEnGestion == ideEtapaEnGestion)).Include(e => e.actividadEnGestion).Select(e => e.actividadEnGestion).OrderBy(p => p.txtActividadEnGestion).ToListAsync();
        }
    }
}
