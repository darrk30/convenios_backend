using BL.Interfaces;
using BL.Services;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace acuerdos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ReportController: ControllerBase
    {
        private readonly ILogger<ReportController> _logger;
        private readonly IReportingService _reportingService;

        public ReportController(ILogger<ReportController> logger, IReportingService reportingService)
        {
            this._logger = logger;
            this._reportingService = reportingService;
        }

        /// <summary>
        /// Devuelve un objeto con toda información necesaria para la pantalla de registro datos de convenio
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en los combo boxes
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("convenio/download")]
        public async Task<FileContentResult> getReporteConvenios([FromQuery] DateTime? fechaInicioToLookFor, [FromQuery] DateTime? fechaFinToLookFor, [FromQuery] int? estadoAcuerdoId, [FromQuery] int? modalidadConvenioId, [FromQuery] int? integranteId, [FromQuery] int? paisId, [FromQuery] int? tipoInstitucionId, [FromQuery] int? sectorPublicPrivadoId)
        {
            string mimeType = "application/vnd.ms-excel";
            var reporte = await _reportingService.GenerarReporteListaConvenios(fechaInicioToLookFor, fechaFinToLookFor, estadoAcuerdoId, modalidadConvenioId, integranteId, paisId, tipoInstitucionId, sectorPublicPrivadoId);

            return File(reporte, mimeType, "reporte.xlsx");
        }
    }
}
