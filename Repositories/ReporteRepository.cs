using wsConvenios.Entitys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using wsConvenios.Models;

namespace wsConvenios.Repositorys
{
    public class ReporteRepository : IReporteRepository
    {
        private readonly ApplicationDbContext _context;

        public ReporteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<DashboardConveniosResponse?> ObtenerDashboardConveniosAsync()
        {
            var convenios = await _context.ConvenioEntity
                .Where(c => c.fecInicio != null && c.ideEstado == 1)
                .ToListAsync();

            var anios = convenios
                .Select(c => c.fecInicio.Value.Year)
                .Union(convenios.Where(c => c.fecFinalizacion != null).Select(c => c.fecFinalizacion.Value.Year))
                .Distinct()
                .OrderBy(x => x)
                .ToList();

            var total = convenios.Count;
            var totalVigentes = convenios.Count(c =>
                c.fecInicio <= DateTime.Today && c.fecFinalizacion >= DateTime.Today);

            var conveniosPorAnio = convenios
                .GroupBy(c => c.fecInicio.Value.Year)
                .Select(g => new ConveniosPorAnioDto
                {
                    Anio = g.Key,
                    Cantidad = g.Count()
                })
                .OrderBy(g => g.Anio)
                .ToList();

            return new DashboardConveniosResponse
            {
                ListaAnios = anios,
                TotalConvenios = total,
                TotalVigentes = totalVigentes,
                ConveniosPorAnio = conveniosPorAnio
            };
        }
    }
}
