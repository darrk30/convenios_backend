using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositories;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace wsConvenios.Controllers
{
    [ApiController]
    [Route("api/correo")]
    [NonController] // Para desactivar este API, no creo que lo necesite de momento
    public class CorreoController : ControllerBase
    {
        private readonly ICorreoService _correoService;

        public CorreoController(ICorreoService correoService)
        {
            _correoService = correoService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            // try
            // {
            await _correoService.EnviarCorreoAsync("castro.alejandro@pucp.edu.pe", "Convenios", "Bienvenidos");

            rpta.exitoso = true;
            rpta.respuesta = 1;
            rpta.mensaje = "";
            // }
            // catch
            // {
            //     rpta.exitoso = false;
            //     rpta.respuesta = 2;
            //     rpta.mensaje = "Error";
            // }
            return rpta;
        }
    }
}
