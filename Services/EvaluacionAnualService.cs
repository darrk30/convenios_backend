
using AutoMapper;
using iText.Commons.Actions.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using wsConvenios.Context;
using wsConvenios.Entities;
using wsConvenios.Models;
using wsConvenios.Repositories;


namespace wsConvenios.Services
{
    public class EvaluacionAnualService : IEvaluacionAnualService
    {
        private readonly IEvaluacionAnualRepository _evaluacionAnualRepository;
        private readonly IMapper _mapper;
        public EvaluacionAnualService(
            IEvaluacionAnualRepository evaluacionAnualRepository,
            IMapper mapper
        )
        {
            _mapper = mapper;
            _evaluacionAnualRepository = evaluacionAnualRepository;
        }

        private static readonly List<(string Mes, string Nombre)> Meses = new()
        {
            ("01","Enero"), ("02","Febrero"), ("03","Marzo"), ("04","Abril"),
            ("05","Mayo"), ("06","Junio"), ("07","Julio"), ("08","Agosto"),
            ("09","Septiembre"), ("10","Octubre"), ("11","Noviembre"), ("12","Diciembre")
        };

        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllByIdConvenioAsync(int ideConvenio)
        {
            var lista = await  _evaluacionAnualRepository.GetAllByIdConvenioAsync(ideConvenio);

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);
        }

        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllAsync()
        {
            var lista = await _evaluacionAnualRepository.GetAllAsync();

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);
        }

        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllByTipoEvaluacionAsync(int tipoEvaluacion)
        {
            var lista = await _evaluacionAnualRepository.GetAllByTipoEvaluacionAsync(tipoEvaluacion);

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);
        }

        public async Task<IEnumerable<SeguimientoMensualResponse>> GetAllEvaluacionMensualAsync(string anio)
        {
            var lista = await _evaluacionAnualRepository.GetAllEvaluacionMensualAsync(anio);

            //Agrupar por Convenio
            var resultado = lista
                .GroupBy(e => e.ideConvenio)
                .Select(g =>
                {
                    var convenio = g.First().convenio;

                    return new SeguimientoMensualResponse
                    {
                        ideConvenio = g.Key,
                        convenio = _mapper.Map<ConvenioResponse>(convenio),

                        periodos = Meses.Select(m =>
                        {
                            var evaluacionMes = g
                                .FirstOrDefault(e => e.txtMes == m.Mes);

                            return new EvaluacionMensualDto
                            {
                                Mes = m.Mes,
                                NombreMes = m.Nombre,
                                IdeEvaluacionAnual = evaluacionMes?.ideEvaluacionAnual,
                                TieneRegistro = evaluacionMes != null,
                                //Evaluacion = evaluacionMes

                                Evaluacion = evaluacionMes == null ? null : new EvaluacionMensualDetalleDto
                                {
                                    ideEvaluacionAnual = evaluacionMes.ideEvaluacionAnual,
                                    txtMes = evaluacionMes.txtMes,
                                    txtAnio = evaluacionMes.txtAnio,
                                    bitCumpleObjetivo = evaluacionMes.bitCumpleObjetivo,
                                    bitTieneInforme = evaluacionMes.bitTieneInforme,
                                    txtActividadEjecutada = evaluacionMes.txtActividadEjecutada,
                                    txtActividadProgramada = evaluacionMes.txtActividadProgramada
                                }

                            };
                        }).ToList()
                    };
                })
                .OrderBy(r => r.ideConvenio)
                .ToList();
                    return resultado;
        }

        public async Task<IEnumerable<SeguimientoMensualResponse>> GetAllEvaluacionMensualFilteredAsync(string? anio, int? ideConvenio, int? ideOficinaProponente, int? ideContraparte)
        {
            var lista = await _evaluacionAnualRepository.GetAllEvaluacionMensualAsync(anio, ideConvenio, ideOficinaProponente, ideContraparte);

            //Agrupar por Convenio
            var resultado = lista
                .GroupBy(e => e.ideConvenio)
                .Select(g =>
                {
                    var convenio = g.First().convenio;

                    return new SeguimientoMensualResponse
                    {
                        ideConvenio = g.Key,
                        convenio = _mapper.Map<ConvenioResponse>(convenio),

                        periodos = Meses.Select(m =>
                        {
                            var evaluacionMes = g
                                .FirstOrDefault(e => e.txtMes == m.Mes);

                            return new EvaluacionMensualDto
                            {
                                Mes = m.Mes,
                                NombreMes = m.Nombre,
                                IdeEvaluacionAnual = evaluacionMes?.ideEvaluacionAnual,
                                TieneRegistro = evaluacionMes != null,
                                //Evaluacion = evaluacionMes

                                Evaluacion = evaluacionMes == null ? null : new EvaluacionMensualDetalleDto
                                {
                                    ideEvaluacionAnual = evaluacionMes.ideEvaluacionAnual,
                                    txtMes = evaluacionMes.txtMes,
                                    txtAnio = evaluacionMes.txtAnio,
                                    bitCumpleObjetivo = evaluacionMes.bitCumpleObjetivo,
                                    bitTieneInforme = evaluacionMes.bitTieneInforme,
                                    txtActividadEjecutada = evaluacionMes.txtActividadEjecutada,
                                    txtActividadProgramada = evaluacionMes.txtActividadProgramada
                                }

                            };
                        }).ToList()
                    };
                })
                .OrderBy(r => r.ideConvenio)
                .ToList();
            return resultado;
        }



        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllFilteredAsync(int tipoEvaluacion, string? anio, IEnumerable<int>? ideTipoConvenio, int? ideEstadoConvenio, IEnumerable<int>? ideOficinaProponente, IEnumerable<int>? ideContraparte, IEnumerable<int>? idePais, int? ideConvenio)
        {
            var lista = await _evaluacionAnualRepository.GetAllFilteredAsync(tipoEvaluacion, anio, ideTipoConvenio, ideEstadoConvenio, ideOficinaProponente, ideContraparte, idePais, ideConvenio);

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);

        }

        public async Task<IEnumerable<EvaluacionAnualResponse>> GetAllExportAsync(EvaluacionAnualReportingQuery filterData)
        {
            //var lista = await _evaluacionAnualRepository.GetAllExportAsync(filterData);
            var lista = await _evaluacionAnualRepository.GetAllFilteredAsync(filterData.tipoReporte, filterData.ideAnio.ToString(), filterData.ideTipoConvenio, filterData.ideEstadoConvenio,filterData.ideOrganoEjecutor, filterData.ideContraparte, filterData.idePais, filterData.ideConvenio);

            return _mapper.Map<List<EvaluacionAnualResponse>>(lista);
        }


        public async Task<EvaluacionAnualResponse> GetByIdAsync(int id)
        {
            var entidad = await _evaluacionAnualRepository.GetByIdAsync(id);
            if (entidad == null) return null;

            return _mapper.Map<EvaluacionAnualResponse>(entidad);

        }

        public async Task<EvaluacionAnualResponse> AddAsync(EvaluacionAnualRequest entidadRequest)
        {
            var entidad = _mapper.Map<EvaluacionAnualEntity>(entidadRequest);

            await _evaluacionAnualRepository.AddAsync(entidad);

            return _mapper.Map<EvaluacionAnualResponse>(entidad);
        }

        public async Task<EvaluacionAnualResponse> UpdateAsync(int id, EvaluacionAnualRequest entidadRequest)
        {
            var entidad = await _evaluacionAnualRepository.GetByIdAsync(id);
            if (entidad == null) return new EvaluacionAnualResponse{};
            
            entidad.ideConvenio = entidadRequest.ideConvenio;
            entidad.txtActividadEjecutada = entidadRequest.txtActividadEjecutada;
            entidad.txtActividadProgramada = entidadRequest.txtActividadProgramada;
            entidad.txtProblemaPresentado = entidadRequest.txtProblemaPresentado;
            entidad.txtPrincipalLogro = entidadRequest.txtPrincipalLogro;
            entidad.txtLeccionAprendida = entidadRequest.txtLeccionAprendida;
            entidad.bitExtension = entidadRequest.bitExtension;
            entidad.fecEvaluacion = entidadRequest.fecEvaluacion;
            entidad.txtActividadEspecifica = entidadRequest.txtActividadEspecifica;
            entidad.bitTieneInforme = entidadRequest.bitTieneInforme;
            entidad.bitCumpleObjetivo = entidadRequest.bitCumpleObjetivo;
            entidad.txtComentarios = entidadRequest.txtComentarios;
            entidad.txtSugerencias = entidadRequest.txtSugerencias;
            entidad.txtAnio = entidadRequest.txtAnio;
            entidad.txtMes = entidadRequest.txtMes;
            entidad.bitMensual = entidadRequest.bitMensual;


            await _evaluacionAnualRepository.UpdateAsync(entidad);

            return _mapper.Map<EvaluacionAnualResponse>(entidad);
        }

        public async Task DeleteAsync(int id)
        {
            await _evaluacionAnualRepository.DeleteAsync(id);
        }
    }
}