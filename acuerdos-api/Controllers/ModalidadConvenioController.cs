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
    public class ModalidadConvenioController : ControllerBase
    {
        private readonly IModalidadConvenioService _modalidadConvenioService;
        private readonly ILogger<ModalidadConvenioController> _logger;

        public ModalidadConvenioController(ILogger<ModalidadConvenioController> logger, IModalidadConvenioService modalidadConvenioService)
        {
            this._modalidadConvenioService = modalidadConvenioService;
            this._logger = logger;
        }

        /// <summary>
        /// Devuelve una lista de nombres de modalidades de convenios con sus respectivos ids, información necesaria para un combo box
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en un combo box
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("combo")]
        public async Task<List<ComboResponse>> getCombo()
        {
            return await _modalidadConvenioService.getCombo();
        }

        /// <summary>
        /// Devuelve una lista de modalidades de convenio según los parámetros de queryParams (page y limit)
        /// </summary>
        /// <param name="queryParams"> </param>
        /// <response code="200"> 
        /// Retorna una objeto llamado PaginacionResponse que tiene información del número total de recursos(totalNumberOfRecords), el número total de páginas(totalPages) y la página actual(currentPage) además de la lista de modalidades(rows)
        /// </response>
        /// <response code="400"> Se retorna cuando el número de página o tamaño de página es inválido </response>
        /// <response code="404"> Se retorna cuando se levanta un error custom adrede en la capa de servicio  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet()]
        public async Task<PaginacionResponse<ModalidadConvenioResponse>> getListaModalidadesConvenio([FromQuery] BasicPaginationQueryParams queryParams)
        {           
            if (queryParams.page <= 0)
            {
                throw new ApiException("El número de página debe ser mayor a 0");
            }

            if (queryParams.limit <= 0)
            {
                throw new ApiException("El tamaño de página debe ser mayor a 0");
            }
            return await _modalidadConvenioService.getListaModalidadesConvenio(queryParams);
        }

        /// <summary>
        /// Devuelve una única modalidad de convenio según el id
        /// </summary>
        /// <param name="id"> Id de la modalidad de Convenio </param>
        /// <response code="200"> Se retorna la modalidad de convenio </response>
        /// <response code="404"> Se retorna cuando no se encuentra la modalidad de convenio con el id pasado  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{id}")]
        public async Task<ModalidadConvenioResponse> getModalidadConvenioById(int id)
        {
            var res = await _modalidadConvenioService.getModalidadConvenioById(id);
            if (res is null)
            {
                throw new KeyNotFoundException("No se encontró la modalidad de Convenio.");
            }
            return res;
        }

        /// <summary>
        /// Permite crear una nueva modalidad de convenio
        /// </summary>
        /// <param name="modalidadConvenioRequest"> Entidad de modalidad de convenio que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="409"> Se retorna cuando la modalidad de convenio ya existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPost]
        public async Task<ResponseDto<int>> guardarNuevaModalidadConvenio([FromBody] ModalidadConvenioRequest modalidadConvenioRequest)
        {
            await _modalidadConvenioService.guardarNuevaModalidadConvenio(modalidadConvenioRequest);            
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Permite actualizar una modalidad de convenio
        /// </summary>
        /// <param name="id"> Id de la modalidad de convenio a actualizar </param>
        /// <param name="modalidadConvenioRequest"> Entidad de modalidad de convenio que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando la modalidad de convenio con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPut("{id}")]
        public async Task<ResponseDto<int>> actualizarModalidadConvenio(int id, [FromBody] ModalidadConvenioRequest modalidadConvenioRequest)
        {            
            await _modalidadConvenioService.actualizarModalidadConvenio(id, modalidadConvenioRequest);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Permite eliminar una modalidad de convenio
        /// </summary>
        /// <param name="id"> Id de la modalidad de convenio a eliminar </param>
        /// <response code="200">
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando la modalidad de convenio con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpDelete("{id}")]
        public async Task<ResponseDto<int>> eliminarModalidadConvenio(int id)
        {
            await _modalidadConvenioService.eliminarModalidadConvenio(id);
            return new ResponseDto<int> { success = true };
        }
    }
}
