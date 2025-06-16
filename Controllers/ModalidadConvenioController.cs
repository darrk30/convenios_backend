using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositorys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;

namespace wsConvenios.Controllers
{   
    [ApiController]
    [Route("api/modalidad-convenio")]
    public class ModalidadConvenioController  : ControllerBase
    {
        private readonly IModalidadConvenioService _modalidadConvenioService;

        public ModalidadConvenioController (IModalidadConvenioService modalidadConvenioService)
        {
            _modalidadConvenioService = modalidadConvenioService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            // try
            // {
                var entidad = await _modalidadConvenioService.GetAllAsync();

                rpta.exitoso = true;
                rpta.respuesta = 1;
                rpta.mensaje = "";
                rpta.datos = entidad;
            // }
            // catch
            // {
            //     rpta.exitoso = false;
            //     rpta.respuesta = 2;
            //     rpta.mensaje = "Error";
            // }
            return rpta;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<RespuestaResponse>> GetByIdAsync(int id)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _modalidadConvenioService.GetByIdAsync(id);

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

        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync(ModalidadConvenioRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _modalidadConvenioService.AddAsync(entidadRequest);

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


        
        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, ModalidadConvenioRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _modalidadConvenioService.UpdateAsync(id, entidadRequest);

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


        [HttpDelete("{id}")]
        public async Task<ActionResult<RespuestaResponse>> DeleteAsync(int id)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                await _modalidadConvenioService.DeleteAsync(id);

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
