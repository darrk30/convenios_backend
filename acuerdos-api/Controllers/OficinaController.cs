using BL.Interfaces;
using DTO.Exceptions;
using DTO.Request;
using DTO.Response;
using DTO;
using Microsoft.AspNetCore.Mvc;
using BL.Services;

namespace acuerdos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OficinaController : ControllerBase
    {
        private readonly IOficinaOUnidadOrganicaService _oficinaOUnidadOrganicaService;
        private readonly IPersonaService _personaService;
        private readonly ILogger<OficinaController> _logger;

        public OficinaController(ILogger<OficinaController> logger, IOficinaOUnidadOrganicaService oficinaOUnidadOrganicaService, IPersonaService personaService)
        {
            this._oficinaOUnidadOrganicaService = oficinaOUnidadOrganicaService;
            this._personaService = personaService;
            this._logger = logger;
        }

        /// <summary>
        /// Devuelve una lista de nombres de oficinas con sus respectivos ids, información necesaria para un combo box
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en un combo box
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("combo")]
        public async Task<List<ComboResponse>> getCombo()
        {
            return await _oficinaOUnidadOrganicaService.getCombo();
        }

        /// <summary>
        /// Devuelve una lista de oficinas según los parámetros de queryParams (page y limit)
        /// </summary>
        /// <param name="queryParams"> </param>
        /// <response code="200"> 
        /// Retorna una objeto llamado PaginacionResponse que tiene información del número total de recursos(totalNumberOfRecords), el número total de páginas(totalPages) y la página actual(currentPage) además de la lista de oficinas(rows)
        /// </response>
        /// <response code="400"> Se retorna cuando el número de página o tamaño de página es inválido </response>
        /// <response code="404"> Se retorna cuando se levanta un error custom adrede en la capa de servicio  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet()]
        public async Task<PaginacionResponse<OficinaOUnidadOrganicaResponse>> getListaOficinas([FromQuery] BasicPaginationQueryParams queryParams)
        {
            if (queryParams.page <= 0)
            {
                throw new ApiException("El número de página debe ser mayor a 0");
            }

            if (queryParams.limit <= 0)
            {
                throw new ApiException("El tamaño de página debe ser mayor a 0");
            }
            return await _oficinaOUnidadOrganicaService.getListaOficinas(queryParams);
        }

        /// <summary>
        /// Devuelve una única oficina según el id
        /// </summary>
        /// <param name="id"> Id de la oficina </param>
        /// <response code="200"> Se retorna la oficina </response>
        /// <response code="404"> Se retorna cuando no se encuentra la oficina con el id pasado  </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{id}")]
        public async Task<OficinaOUnidadOrganicaResponse> getOficinaById(int id)
        {
            var res = await _oficinaOUnidadOrganicaService.getOficinaById(id);
            if (res is null)
            {
                throw new KeyNotFoundException("No se encontró la oficina.");
            }
            return res;
        }

        /// <summary>
        /// Permite crear una nueva oficina
        /// </summary>
        /// <param name="oficinaRequest"> Entidad de oficina que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="409"> Se retorna cuando la oficina ya existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPost]
        public async Task<ResponseDto<int>> guardarNuevaOficina([FromBody] OficinaRequest oficinaRequest)
        {
            await _oficinaOUnidadOrganicaService.guardarNuevaOficina(oficinaRequest);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Permite actualizar una oficina
        /// </summary>
        /// <param name="id"> Id de la oficina a actualizar </param>
        /// <param name="oficinaRequest"> Entidad de oficina que se desea guardar (sin id). </param>
        /// <response code="200"> 
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando la oficina con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpPut("{id}")]
        public async Task<ResponseDto<int>> actualizarOficina(int id, [FromBody] OficinaRequest oficinaRequest)
        {
            await _oficinaOUnidadOrganicaService.actualizarOficina(id, oficinaRequest);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Permite eliminar una oficina
        /// </summary>
        /// <param name="id"> Id de la oficina a eliminar </param>
        /// <response code="200">
        /// Devuelve una clase Response Dto con success = true si todo salió bien, caso contrario devuelve el código de error respectivo
        /// </response>
        /// <response code="404"> Se retorna cuando la oficina con el id pasado no existe </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpDelete("{id}")]
        public async Task<ResponseDto<int>> eliminarOficina(int id)
        {
            await _oficinaOUnidadOrganicaService.eliminarOficina(id);
            return new ResponseDto<int> { success = true };
        }

        /// <summary>
        /// Devuelve una lista de nombres completos de personas con sus respectivos ids, información necesaria para un combo box
        /// </summary>
        /// <param name="id"> Id de la oficina de la que se quiere listar su personal </param>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en un combo box
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("{id}/combo")]
        public async Task<List<ComboResponse>> getComboPersonalByOficinaId(int id)
        {
            return await _personaService.getComboByOficinaId(id);
        }
    }
}
