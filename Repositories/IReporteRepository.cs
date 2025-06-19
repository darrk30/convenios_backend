using wsConvenios.Entitys;
using wsConvenios.Models;


namespace wsConvenios.Repositorys
{
    public interface IReporteRepository
    {
        Task<DashboardConveniosResponse?> ObtenerDashboardConveniosAsync();
    }
}
