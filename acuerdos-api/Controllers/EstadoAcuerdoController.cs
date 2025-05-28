using BL.Interfaces;
using BL.Services;
using DTO;
using DTO.Exceptions;
using DTO.Request;
using DTO.Response;
using Microsoft.AspNetCore.Mvc;

namespace acuerdos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EstadoAcuerdoController: ControllerBase
    {
        private readonly IEstadoAcuerdoService _estadoAcuerdoService;
        private readonly ILogger<EstadoAcuerdoController> _logger;

        public EstadoAcuerdoController(ILogger<EstadoAcuerdoController> logger, IEstadoAcuerdoService estadoAcuerdoService)
        {
            this._estadoAcuerdoService = estadoAcuerdoService;
            this._logger = logger;
        }

        /// <summary>
        /// Devuelve una lista de nombres de estados de acuerdos con sus respectivos ids, información necesaria para un combo box
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en un combo box
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("combo")]
        public async Task<List<ComboResponse>> getCombo()
        {
            return await _estadoAcuerdoService.getCombo();
        }

        /// <summary>
        /// Devuelve una lista de estados de acuerdos según los parámetros de queryParams (page y limit)
        /// </summary>
        /// <param name="queryParams"> </param>
        /// <response code="200"> 
        /// Retorna una objeto llamado PaginacionResponse que tiene información del número total de recursos(totalNumberOfRecords), el número total de páginas(totalPages) y la página actual(currentPage) además de la lista de estados de acuerdos(rows)
        /// </response>
        /// <response code="400"> Se retorna cuando el número de página o tamaño de página es inválido </response>
        /// <response code="404"> Se retorna cuando se levanta un error custom adrede en la capa de servicio  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet()]
        public async Task<PaginacionResponse<EstadoAcuerdoResponse>> getListaEstadosAcuerdos([FromQuery] BasicPaginationQueryParams queryParams)
        {
            if (queryParams.page <= 0)
            {
                throw new ApiException("El número de página debe ser mayor a 0");
            }

            if (queryParams.limit <= 0)
            {
                throw new ApiException("El tamaño de página debe ser mayor a 0");
            }
            return await _estadoAcuerdoService.getListaEstadosAcuerdos(queryParams);
        }

        /// <summary>
        /// Devuelve un único estado de acuerdo según el id
        /// </summary>
        /// <param name="id"> Id del estado de acuerdo </param>
        /// <response code="200"> Se retorna el estado de acuerdo </response>
        /// <response code="404"> Se retorna cuando no se encuentra el estado de acuerdo con el id pasado  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{id}")]
        public async Task<EstadoAcuerdoResponse> getEstadoAcuerdoById(int id)
        {
            var res = await _estadoAcuerdoService.getEstadoAcuerdoById(id);
            if (res is null)
            {
                throw new KeyNotFoundException("No se encontró el estado de acuerdo.");
            }
            return res;
        }

        /// <summary>
        /// Permite crear un nuevo estado de acuerdo
        /// </summary>
        /// <param name="estadoAcuerdoRequest"> Entidad de estado de acuerdo que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="409"> Se retorna cuando el estado de acuerdo ya existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPost]
        public async Task<ResponseDto<int>> guardarNuevoEstadoAcuerdo([FromBody] EstadoAcuerdoRequest estadoAcuerdoRequest)
        {
            await _estadoAcuerdoService.guardarNuevoEstadoAcuerdo(estadoAcuerdoRequest);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Permite actualizar un estado de acuerdo
        /// </summary>
        /// <param name="id"> Id del estado de acuerdo a actualizar </param>
        /// <param name="estadoAcuerdoRequest"> Entidad de estado de acuerdo que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando el estado de acuerdo con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPut("{id}")]
        public async Task<ResponseDto<int>> actualizarEstadoAcuerdo(int id, [FromBody] EstadoAcuerdoRequest estadoAcuerdoRequest)
        {
            await _estadoAcuerdoService.actualizarEstadoAcuerdo(id, estadoAcuerdoRequest);
            return new ResponseDto<int> { success = true };
        }        
    }
}
