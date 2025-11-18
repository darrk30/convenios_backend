using System.Collections.Generic;
using wsConvenios.Entities;

//using wsConvenios.Models.Request;
using wsConvenios.Models;
namespace wsConvenios.Services
{
    public interface IReporteService
    {
        Task<DashboardConveniosResponse?> ObtenerDashboardConveniosAsync();
    }
}
