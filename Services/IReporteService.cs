using System.Collections.Generic;
using wsConvenios.Entitys;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IReporteService
    {
        Task<DashboardConveniosResponse?> ObtenerDashboardConveniosAsync();
    }
}
