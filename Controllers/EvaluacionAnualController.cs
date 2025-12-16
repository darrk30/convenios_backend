using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using wsConvenios.Context;
using wsConvenios.Models;
using wsConvenios.Repositories;
using wsConvenios.Services;

namespace wsConvenios.Controllers
{
    [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR,CONVENIOS_ROL_SUPERVISOR")]
    [ApiController]
    [Route("api/evaluacion-anual")]
    public class EvaluacionAnualController : ControllerBase
    {
        private readonly IEvaluacionAnualService _evaluacionAnualService;

        public EvaluacionAnualController(IEvaluacionAnualService evaluacionAnualService)
        {
            _evaluacionAnualService = evaluacionAnualService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.GetAllAsync();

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

        [HttpGet("get-all-by-convenio/{ideConvenio}")]
        public async Task<ActionResult<RespuestaResponse>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.GetAllByIdConvenioAsync(ideConvenio);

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

        [HttpGet("get-all-by-tipo-evaluacion/{tipoEvaluacion}")]
        public async Task<ActionResult<RespuestaResponse>> GetAllByTipoEvaluacionAsync(int tipoEvaluacion)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.GetAllByTipoEvaluacionAsync(tipoEvaluacion);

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

        [HttpGet("get-all-seguimiento-mensual/{anio}")]
        public async Task<ActionResult<RespuestaResponse>> GetAllEvaluacionMensualAsync(string anio)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.GetAllEvaluacionMensualAsync(anio);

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

        [HttpGet("get-all-seguimiento-mensual-filtered")]
        public async Task<ActionResult<RespuestaResponse>> GetAllEvaluacionMensualAsync(
            [FromQuery] string? anio,
             [FromQuery] int? ideConvenio,
              [FromQuery] int? ideOficinaProponente,
               [FromQuery] int? ideContraparte)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.GetAllEvaluacionMensualFilteredAsync(anio,ideConvenio,ideOficinaProponente,ideContraparte);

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
                var entidad = await _evaluacionAnualService.GetByIdAsync(id);

                if (entidad == null)
                {
                    return NotFound();
                }

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.dato = entidad;
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR")]
        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync(EvaluacionAnualRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.AddAsync(entidadRequest);

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.dato = entidad;
            }
            catch
            {
                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
            }
            return rpta;
        }


        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, EvaluacionAnualRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.UpdateAsync(id, entidadRequest);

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

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR")]
        [HttpDelete("{id}")]
        public async Task<ActionResult<RespuestaResponse>> DeleteAsync(int id)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                await _evaluacionAnualService.DeleteAsync(id);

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
