using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositorys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace wsConvenios.Controllers
{
    [ApiController]
    [Route("api/correo")]
    [AllowAnonymous]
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
            await _correoService.EnviarCorreoAsync("cesar.gago.egocheaga@gmail.com", "Convenios", "Bienvenidos");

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
