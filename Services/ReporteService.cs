
using AutoMapper;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class ReporteService : IReporteService
    {
        private readonly IReporteRepository _reporteRepository;
        private readonly IMapper _mapper;
        public ReporteService(
            IReporteRepository reporteRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _reporteRepository = reporteRepository;
        }

        public async Task<DashboardConveniosResponse?> ObtenerDashboardConveniosAsync()
        {
            return await _reporteRepository.ObtenerDashboardConveniosAsync();
        }
    }
}