using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositories;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using Microsoft.AspNetCore.Authorization;

namespace wsConvenios.Controllers
{
    [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR,CONVENIOS_ROL_SUPERVISOR")]
    [ApiController]
    [Route("api/reporte")]
    public class ReporteController : ControllerBase
    {
         private readonly IReporteService _reporteService;

         public ReporteController(IReporteService reporteService)
        {
            _reporteService = reporteService;
        }

        [HttpGet("dashboard")]
        public async Task<ActionResult<DashboardConveniosResponse>> GetRangoAnios()
        {
            RespuestaResponse rpta = new RespuestaResponse();

            var result = await _reporteService.ObtenerDashboardConveniosAsync();
            return Ok(result);
            // try
            // {
            // var entidad = await _reporteService.ObtenerRangoDeAniosAsync();

            // rpta.exitoso = true;
            // rpta.respuesta = 1;
            // rpta.mensaje = "";
            // rpta.dato = entidad;
            // }
            // catch
            // {
            //     rpta.exitoso = false;
            //     rpta.respuesta = 2;
            //     rpta.mensaje = "Error";
            // }
        }
    }
}
