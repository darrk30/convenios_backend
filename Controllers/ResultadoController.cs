using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositories;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace wsConvenios.Controllers
{
    [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR,CONVENIOS_ROL_SUPERVISOR")]
    [ApiController]
    [Route("api/resultado")]
    public class ResultadoController  : ControllerBase
    {
        private readonly IResultadoService _resultadoService;

        public ResultadoController (IResultadoService resultadoService)
        {
            _resultadoService = resultadoService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _resultadoService.GetAllAsync();

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.datos = entidad;
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }

        [HttpGet("get-all-resultado-by-convenio/{ideConvenio}")]
        public async Task<ActionResult<RespuestaResponse>> GetAllResultadoByIdConvenioAsync(int ideConvenio)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _resultadoService.GetAllResultadoByIdConvenioAsync(ideConvenio);

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.datos = entidad;
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RespuestaResponse>> GetByIdAsync(int id)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _resultadoService.GetByIdAsync(id);

                if (entidad == null)
                {
                    return NotFound();
                }

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.datos = entidad;
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync(ResultadoRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            // try
            // {
                var entidad = await _resultadoService.AddAsync(entidadRequest);

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.dato = entidad;
            // }
            // catch
            // {
            //     rpta.exitoso = false;
            //     rpta.respuesta = 2;
            //     rpta.mensaje = "Error";
            // }
            return rpta;
        }


        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, ResultadoRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _resultadoService.UpdateAsync(id, entidadRequest);

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<RespuestaResponse>> DeleteAsync(int id)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                await _resultadoService.DeleteAsync(id);

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.datos = null;
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }
    }
}
