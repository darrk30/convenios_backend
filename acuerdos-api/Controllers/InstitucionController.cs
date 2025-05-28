using BL.Interfaces;
using BL.Services;
using DTO;
using DTO.Exceptions;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace acuerdos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class InstitucionController
    {
        private readonly IInstitucionService _institucionService;
        private readonly ILogger<InstitucionController> _logger;

        public InstitucionController(ILogger<InstitucionController> logger, IInstitucionService institucionService)
        {
            this._institucionService = institucionService;
            this._logger = logger;
        }

        /// <summary>
        /// Devuelve una lista de nombres de instituciones con sus respectivos ids, información necesaria para un combo box
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en un combo box
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("combo")]
        public async Task<List<ComboResponse>> getCombo()
        {
            return await _institucionService.getCombo();
        }
    }
}
