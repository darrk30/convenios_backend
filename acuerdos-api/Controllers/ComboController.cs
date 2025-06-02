using BL.Interfaces;
using DTO.Exceptions;
using DTO.Request;
using DTO.Response;
using DTO;
using Microsoft.AspNetCore.Mvc;
using BL.Services;
using UAParser;

namespace acuerdos_api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ComboController: ControllerBase
    {
        private readonly IOficinaOUnidadOrganicaService _oficinaOUnidadOrganicaService;
        private readonly IModalidadConvenioService _modalidadConvenioService;
        private readonly IPaisService _paisService;
        private readonly IEstadoAcuerdoService _estadoAcuerdoService;
        private readonly IConvenioService _convenioService;
        private readonly IInstitucionService _institucionService;
        private readonly ITipoInstitucionService _tipoInstitucionService;
        private readonly ISectorPublicoPrivadoService _sectorPublicoPrivadoService;
        private readonly ITipoCoordinadorExternoService _tipoCoordinadorExternoService;

        private readonly ILogger<ComboController> _logger;

        public ComboController(ILogger<ComboController> logger, IOficinaOUnidadOrganicaService oficinaOUnidadOrganicaService, IModalidadConvenioService modalidadConvenioService, IPaisService paisService, IEstadoAcuerdoService estadoAcuerdoService, IConvenioService convenioService, IInstitucionService institucionService, ITipoInstitucionService tipoInstitucionService, ISectorPublicoPrivadoService sectorPublicoPrivadoService, ITipoCoordinadorExternoService tipoCoordinadorExternoService)
        {
            this._oficinaOUnidadOrganicaService = oficinaOUnidadOrganicaService;
            this._modalidadConvenioService = modalidadConvenioService;
            this._paisService = paisService;
            this._estadoAcuerdoService = estadoAcuerdoService;
            this._convenioService = convenioService;
            this._institucionService = institucionService;
            this._tipoInstitucionService = tipoInstitucionService;
            this._sectorPublicoPrivadoService = sectorPublicoPrivadoService;
            this._tipoCoordinadorExternoService = tipoCoordinadorExternoService;
            this._logger = logger;
        }

        /// <summary>
        /// Devuelve un objeto con toda información necesaria para la pantalla de registro datos de convenio
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en los combo boxes
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("datos-convenio")]
        public async Task<DatosConvenioCombosResponse> getCombosDatosConvenio()
        {
            return new DatosConvenioCombosResponse
            {
                modalidadesConvenios = await _modalidadConvenioService.getCombo()
            };
        }

        /// <summary>
        /// Devuelve un objeto con toda información necesaria para la pantalla de visualizacion de lista de convenios. Se tiene una lista de objetos ComboResponse(objeto con id y nombre) asociado a los atributo estadosConvenios, modalidadesConvenios, nombresContrapartes, paises, tiposInstituciones y sectorPublicoPrivado, para el caso del atributo year se tiene solo una lista de los años de inicio de los convenios en lugar de una lista de objetos
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en los combo boxes
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("vista-convenios")]
        public async Task<VistaConveniosCombosResponse> getCombosVistaConvenios()
        {
            return new VistaConveniosCombosResponse
            {
                estadosConvenios = await _estadoAcuerdoService.getCombo(),
                years = await _convenioService.getYearsCombo(),
                modalidadesConvenios = await _modalidadConvenioService.getCombo(),
                nombresContrapartes = await _institucionService.getCombo(),
                paises = await _paisService.getCombo(),
                tiposInstituciones = await _tipoInstitucionService.getCombo(),
                sectorPublicoPrivado = await _sectorPublicoPrivadoService.getCombo()
            };
        }

        /// <summary>
        /// Devuelve un objeto con toda información necesaria para la pantalla de registro de contrapartes. Se tiene una lista de objetos ComboResponse(objeto con id y nombre) asociado a los atributos nombresContrapartes y tipoCoordinadoresExternos
        /// </summary>
        /// <response code="200"> 
        /// Retorna la información para su mapeo respectivo en los combo boxes
        /// </response>
        /// <response code="500"> Error interno del servidor </response>
        [HttpGet("registro-contrapartes")]
        public async Task<RegistroContrapartesCombo> getCombosRegistroContraparte()
        {
            return new RegistroContrapartesCombo
            {
                nombresContrapartes = await _institucionService.getCombo(),
                tipoCoordinadoresExternos = await _tipoCoordinadorExternoService.getCombo(),
            };
        }
    }
}
