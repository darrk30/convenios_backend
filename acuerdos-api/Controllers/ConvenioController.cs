using BL.Interfaces;
using DTO;
using DTO.Exceptions;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace acuerdos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConvenioController: ControllerBase
    {
        private readonly IConvenioService _convenioService;
        private readonly ILogger<ConvenioController> _logger;

        public ConvenioController(ILogger<ConvenioController> logger, IConvenioService convenioService)
        {
            this._convenioService = convenioService;
            this._logger = logger;
        }


        /// <summary>
        /// Devuelve una lista de convenios según los parámetros de queryParams (estadoAcuerdoId, modalidadConvenioId, integranteId, paisId, tipoInstitucionId, sectorPublicPrivadoId, year, page y limit)
        /// </summary>
        /// <param name="queryParams"> </param>
        /// <response code="200"> 
        /// Retorna una objeto llamado PaginacionResponse que tiene información del número total de recursos(totalNumberOfRecords), el número total de páginas(totalPages) y la página actual(currentPage) además de la lista de convenios(rows)
        /// </response>
        /// <response code="400"> Se retorna cuando el número de página o tamaño de página es inválido </response>
        /// <response code="404"> Se retorna cuando se levanta un error custom adrede en la capa de servicio  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet()]
        public async Task<PaginacionResponse<AcuerdoResponse>> getListaConvenios([FromQuery] ConveniosQueryParams queryParams)
        {
            if (queryParams.page <= 0)
            {
                throw new ApiException("El número de página debe ser mayor a 0");
            }

            if (queryParams.limit <= 0)
            {
                throw new ApiException("El tamaño de página debe ser mayor a 0");
            }
            return await _convenioService.getListaConvenios(queryParams);
        }

        /// <summary>
        /// Devuelve un único convenio según el id
        /// </summary>
        /// <param name="id"> Id del Convenio </param>
        /// <response code="200"> Se retorna el convenio </response>
        /// <response code="404"> Se retorna cuando no se encuentra el convenio con el id pasado  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{id}")]
        public async Task<AcuerdoResponse> getConvenioById(int id)
        {
            var res = await _convenioService.getConvenioById(id);
            if (res is null)
            {
                throw new KeyNotFoundException("No se encontró el convenio.");
            }
            return res;
        }

        /// <summary>
        /// Permite crear un nuevo convenio
        /// </summary>
        /// <param name="convenioRequest"> Entidad de convenio que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien y data igual al id del nuevo convenio, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="409"> Se retorna cuando ya existe un convenio con ese nombre idéntico </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPost]
        public async Task<ResponseDto<int>> guardarNuevoConvenio([FromBody] AcuerdoRequest convenioRequest)
        {
            int nuevoConvenioId = await _convenioService.guardarNuevoConvenio(convenioRequest);
            return new ResponseDto<int> { success = true, data = nuevoConvenioId };
        }

        /// <summary>
        /// Permite actualizar un convenio
        /// </summary>
        /// <param name="id"> Id del convenio a actualizar </param>
        /// <param name="convenioRequest"> Entidad de convenio que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando el convenio con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPut("{id}")]
        public async Task<ResponseDto<int>> actualizarConvenio(int id, [FromBody] AcuerdoRequest convenioRequest)
        {
            await _convenioService.actualizarConvenio(id, convenioRequest);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Permite eliminar un convenio
        /// </summary>
        /// <param name="id"> Id del convenio a eliminar </param>
        /// <response code="200">
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando el convenio con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpDelete("{id}")]
        public async Task<ResponseDto<int>> eliminarConvenio(int id)
        {
            await _convenioService.eliminarConvenio(id);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Devuelve la información de datos de itp de un convenio
        /// </summary>
        /// <param name="convenioId"> Id del convenio </param>
        /// <response code="200"> 
        /// Devuelve un objeto con la información necesaria para cargarse en la sección datos-itp de la modificación de un convenio
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{convenioId}/datos-itp")]
        public async Task<DatosITPResponse> getDatosItp(int convenioId)
        {
            var res = await _convenioService.getDatosConveniosById(convenioId);
            if (res is null)
            {
                throw new KeyNotFoundException("No se encontró el convenio.");
            }

            return res;
        }

        /// <summary>
        /// Permite actualizar la información de datos de itp de un convenio
        /// </summary>
        /// <param name="convenioId"> Id del convenio </param>
        /// <param name="convenioRequest"> Informacion de la pantalla de registro de convenios, sección datos del itp </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPut("{convenioId}/datos-itp")]
        public async Task<ResponseDto<int>> actualizarDatosItp(int convenioId, [FromBody] DatosITPRequest convenioRequest)
        {
            await _convenioService.actualizarDatosConvenios(convenioId, convenioRequest);
            await _convenioService.actualizarProponentes(convenioId, convenioRequest.proponentes);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Devuelve la información de datos de contrapartes de un convenio
        /// </summary>
        /// <param name="convenioId"> Id del convenio </param>
        /// <response code="200"> 
        /// Devuelve un objeto con la información necesaria para cargarse en la sección datos-contrapartes de la modificación de un convenio
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{convenioId}/datos-contrapartes")]
        public async Task<ContrapartesResponse> getDatosContrapartes(int convenioId)
        {
            var res = await _convenioService.getDatosContrapartesById(convenioId);
            if (res is null)
            {
                throw new KeyNotFoundException("No se encontró el convenio.");
            }

            return res;
        }

        /// <summary>
        /// Permite actualizar información de contrapartes un convenio
        /// </summary>
        /// <param name="convenioId"> Id del convenio </param>
        /// <param name="convenioRequest"> Informacion de la pantalla de registro de convenios, sección contrapartes </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPut("{convenioId}/datos-contrapartes")]
        public async Task<ResponseDto<int>> actualizarDatosContrapartes(int convenioId, [FromBody] ContrapartesRequest convenioRequest)
        {
            //await _convenioService.guardarDatosConvenios(convenioId, convenioRequest);
            //await _convenioService.guardarProponentes(convenioId, convenioRequest.proponentes);

            await _convenioService.actualizarContrapartes(convenioId, convenioRequest);
            return new ResponseDto<int> { success = true };
        }
    }
}
