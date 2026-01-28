using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using Microsoft.AspNetCore.Authorization;

namespace wsConvenios.Controllers
{
    [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR,CONVENIOS_ROL_SUPERVISOR")]
    [ApiController]
    [Route("api/etapa-gestion")]
    public class EtapaEnGestionController : ControllerBase
    {
        private readonly IEtapaEnGestionService _etapaEnGestionService;
        private readonly IActividadEnGestionService _actividadEnGestionService;

        public EtapaEnGestionController(IEtapaEnGestionService etapaEnGestionService, IActividadEnGestionService actividadEnGestionService)
        {
            _etapaEnGestionService = etapaEnGestionService;
            _actividadEnGestionService = actividadEnGestionService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            var entidad = await _etapaEnGestionService.GetAllAsync();

            rpta.exitoso = true;
            rpta.respuesta = 1;
            rpta.mensaje = "";
            rpta.datos = entidad;

            return rpta;
        }

        [HttpGet("{ideEtapaEnGestion}/actividad-en-gestion")]
        public async Task<ActionResult<RespuestaResponse>> GetAllActividadesEnGestionAsync([FromRoute] int ideEtapaEnGestion)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            var entidad = await _actividadEnGestionService.GetAllByIdeEtapaEnGestionAsync(ideEtapaEnGestion);

            rpta.exitoso = true;
            rpta.respuesta = 1;
            rpta.mensaje = "";
            rpta.datos = entidad;

            return rpta;
        }
    }
}
