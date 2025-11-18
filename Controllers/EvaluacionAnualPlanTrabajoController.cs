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
    [Route("api/evaluacion-anual-plan-trabajo")]
    public class EvaluacionAnualPlanTrabajoController : ControllerBase
    {
        private readonly IEvaluacionAnualPlanTrabajoService _evaluacionAnualPlanTrabajoService;

        public EvaluacionAnualPlanTrabajoController(IEvaluacionAnualPlanTrabajoService evaluacionAnualPlanTrabajoService)
        {
            _evaluacionAnualPlanTrabajoService = evaluacionAnualPlanTrabajoService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualPlanTrabajoService.GetAllAsync();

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
                var entidad = await _evaluacionAnualPlanTrabajoService.GetAllByIdConvenioAsync(ideConvenio);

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
                var entidad = await _evaluacionAnualPlanTrabajoService.GetByIdAsync(id);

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

        // [HttpPost]
        // public async Task<ActionResult<RespuestaResponse>> AddAsync(EvaluacionAnualPlanTrabajoRequest entidadRequest)
        // {
        //     RespuestaResponse rpta = new RespuestaResponse();
        //     try
        //     {
        //         var entidad = await _evaluacionAnualPlanTrabajoService.AddAsync(entidadRequest);

        //         rpta.exitoso = true;
        //         rpta.respuesta = 1;
        //         rpta.mensaje = "";
        //         rpta.dato = entidad;
        //     }
        //     catch
        //     {
        //         rpta.exitoso = false;
        //         rpta.respuesta = 2;
        //         rpta.mensaje = "Error";
        //     }
        //     return rpta;
        // }


        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, [FromForm] EvaluacionAnualPlanTrabajoRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {

                if (entidadRequest.archivo != null && entidadRequest.archivo.Length != 0)
                {
                    string fileExtension = Path.GetExtension(entidadRequest.archivo.FileName);
                    //entidadRequest.uuid = Guid.NewGuid();

                    entidadRequest.txtArchivoEvidencia = entidadRequest?.archivo?.FileName;

                    string uuidFileName = $"{entidadRequest.uuid}{fileExtension}";

                    entidadRequest.txtArchivoEvidenciaRuta = uuidFileName;

                    //var entidad = await _convenioService.AddAsync(entidadRequest);

                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/evaluacion_anual_plan_trabajo", uuidFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await entidadRequest.archivo.CopyToAsync(stream);
                    }
                }
                
                var entidad = await _evaluacionAnualPlanTrabajoService.UpdateAsync(id, entidadRequest);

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
                await _evaluacionAnualPlanTrabajoService.DeleteAsync(id);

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

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR")]
        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync([FromForm] EvaluacionAnualPlanTrabajoRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                if (entidadRequest.archivo == null || entidadRequest.archivo.Length == 0)
                {
                    return BadRequest("Debe adjuntar un archivo PDF.");
                }

                string fileExtension = Path.GetExtension(entidadRequest.archivo.FileName);

                entidadRequest.uuid = Guid.NewGuid();
                entidadRequest.txtArchivoEvidencia = entidadRequest?.archivo?.FileName;

                string uuidFileName = $"{entidadRequest.uuid}{fileExtension}";

                entidadRequest.txtArchivoEvidenciaRuta = uuidFileName;

                var entidad = await _evaluacionAnualPlanTrabajoService.AddAsync(entidadRequest);

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/evaluacion_anual_plan_trabajo", uuidFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await entidadRequest.archivo.CopyToAsync(stream);
                }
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
        

        [HttpGet("descargar/{uuid}")]
        public async Task<IActionResult> GetDescargaArchivo(Guid uuid)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualPlanTrabajoService.GetByUuidAsync(uuid);

                //var informe = await _context.InformeEntity.Where(x => x.cvd == cvd).FirstOrDefaultAsync();

                if (entidad == null)
                {
                    rpta.exitoso = false;
                    rpta.respuesta = 2;
                    rpta.mensaje = "Informe no encontrado";
                    return Ok(rpta);
                }

                // Ruta del archivo PDF original
                var archivoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/evaluacion_anual_plan_trabajo", entidad.txtArchivoEvidenciaRuta);

                // Verificar si el archivo existe
                if (!System.IO.File.Exists(archivoPath))
                {
                    rpta.exitoso = false;
                    rpta.respuesta = 2;
                    rpta.mensaje = "Archivo PDF no encontrado.";
                    return Ok(rpta);
                }


                // Leer el archivo PDF modificado en un FileStream
                var fileStream = new FileStream(archivoPath, FileMode.Open, FileAccess.Read);

                // Si todo es exitoso, devolver el archivo PDF como FileStreamResult
                return new FileStreamResult(fileStream, "application/pdf")
                {
                    FileDownloadName = entidad.txtArchivoEvidencia // Nombre del archivo descargado
                };
            }
            catch (Exception ex)
            {
                // Manejo de excepciones
                //return BadRequest($"Error al generar el PDF: {ex.Message}");

                rpta.exitoso = false;
                rpta.respuesta = 2;
                rpta.mensaje = "Error";
                return BadRequest(rpta);
            }
        }
    }
}
