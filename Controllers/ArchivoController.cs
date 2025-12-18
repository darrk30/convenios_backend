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
    [Route("api/archivo")]
    public class ArchivoController : ControllerBase
    {
        private readonly IArchivoService _archivoService;
        private readonly IWebHostEnvironment _env;

        public ArchivoController(IArchivoService archivoService, IWebHostEnvironment env)
        {
            _archivoService = archivoService;
            _env = env;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _archivoService.GetAllAsync();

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

        [HttpGet("get-all-archivo-by-convenio/{ideConvenio}")]
        public async Task<ActionResult<RespuestaResponse>> GetAllResultadoByIdConvenioAsync(int ideConvenio)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _archivoService.GetAllResultadoByIdConvenioAsync(ideConvenio);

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
                var entidad = await _archivoService.GetByIdAsync(id);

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
        // public async Task<ActionResult<RespuestaResponse>> AddAsync(ArchivoRequest entidadRequest)
        // {
        //     RespuestaResponse rpta = new RespuestaResponse();
        //     try
        //     {
        //         var entidad = await _archivoService.AddAsync(entidadRequest);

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


        [HttpGet("descargar-by-filename/{nombreArchivo}")]
        public IActionResult Descargar(string nombreArchivo)
        {
            // Ruta donde se almacenan los archivos
            var rutaArchivos = Path.Combine(_env.WebRootPath, "files");

            var rutaCompleta = Path.Combine(rutaArchivos, nombreArchivo);

            if (!System.IO.File.Exists(rutaCompleta))
            {
                return NotFound("Archivo no encontrado");
            }

            var contentType = "application/octet-stream";
            var fileBytes = System.IO.File.ReadAllBytes(rutaCompleta);

            return File(fileBytes, contentType, nombreArchivo);
        }




        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, ArchivoRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _archivoService.UpdateAsync(id, entidadRequest);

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
                await _archivoService.DeleteAsync(id);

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

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync([FromForm] ArchivoRequest entidadRequest)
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
                entidadRequest.txtArchivo = entidadRequest?.archivo?.FileName;

                string uuidFileName = $"{entidadRequest.uuid}{fileExtension}";

                entidadRequest.txtArchivoRuta = uuidFileName;

                var entidad = await _archivoService.AddAsync(entidadRequest);

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/archivos", uuidFileName);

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
                var entidad = await _archivoService.GetByUuidAsync(uuid);

                //var informe = await _context.InformeEntity.Where(x => x.cvd == cvd).FirstOrDefaultAsync();

                if (entidad == null)
                {
                    rpta.exitoso = false;
                    rpta.respuesta = 2;
                    rpta.mensaje = "Informe no encontrado";
                    return Ok(rpta);
                }

                // Ruta del archivo PDF original
                var archivoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/archivos", entidad.txtArchivoRuta);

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
                    FileDownloadName = entidad.txtArchivo // Nombre del archivo descargado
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
