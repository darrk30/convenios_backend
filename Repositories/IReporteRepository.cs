using wsConvenios.Entities;
using wsConvenios.Models;


namespace wsConvenios.Repositories
{
    public interface IReporteRepository
    {
        Task<DashboardConveniosResponse?> ObtenerDashboardConveniosAsync();
    }
}
