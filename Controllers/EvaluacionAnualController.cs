using iText.Kernel.Pdf;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using OfficeOpenXml;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
//using OfficeOpenXml;
using System.Drawing;
using System.Globalization;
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

        [HttpGet("get-all-filtered")]
        public async Task<ActionResult<RespuestaResponse>> GetAllByTipoEvaluacionAsync(
            [FromQuery] int tipoEvaluacion, [FromQuery] string? anio, [FromQuery] List<int>? ideTipoConvenio, [FromQuery] int? ideEstadoConvenio,
            [FromQuery] List<int>? ideOficinaProponente, [FromQuery] List<int>? ideContraparte, [FromQuery] List<int>? idePais, [FromQuery] int? ideConvenio
         )
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _evaluacionAnualService.GetAllFilteredAsync(tipoEvaluacion,anio,ideTipoConvenio,ideEstadoConvenio,ideOficinaProponente,ideContraparte, idePais, ideConvenio);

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


        [HttpGet("export-to-excel")]
        public async Task<ActionResult> ExportToExcel([FromQuery] EvaluacionAnualReportingQuery filterData)
        {
            //Respuesta rpta = new Respuesta();
            // Obtener datos filtrados de la entidad
            var datos = await _evaluacionAnualService.GetAllExportAsync(filterData);

            if (datos == null || datos.Count() == 0)
            {
                return NotFound("No se encontraron registros para los filtros proporcionados.");
            }

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            // Crear el archivo Excel
            using (var package = new ExcelPackage())
            {
                string wsName = filterData.tipoReporte == 1 ? "Evaluacion" : "Seguimiento";
                var worksheet = package.Workbook.Worksheets.Add(wsName);

                // Encabezado de la tabla
                string[] headers = new string[]
                {
                    "N°","CONVENIO VIGENTE", "FECHA DE INICIO", "FECHA DE TERMINO", "FECHA DE EVALUACION", "ACTIVIDAD PROGRAMADA",
                    "ACTIVIDAD EJECUTADA","PROBLEMA PRESENTADO", "PRINCIPAL LOGRO", "CUMPLE EL OBJETIVO","CONCLUSIONES","RECOMENDACIONES"
                };

                // Insertar los encabezados en la fila 1
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Aplicar formato a los encabezados
                using (var range = worksheet.Cells["A1:L1"])
                {
                    //range.Style.Font.Bold = true;
                    //range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //range.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#B4C6E7"));

                    //// Aplicar bordes
                    //range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    range.Style.Font.Bold = true;
                    range.Style.Font.Size = 12;
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(
                        System.Drawing.Color.FromArgb(180, 198, 231)); // Azul suave

                    range.Style.Border.Top.Style =
                    range.Style.Border.Bottom.Style =
                    range.Style.Border.Left.Style =
                    range.Style.Border.Right.Style =
                        OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    range.Style.Border.Top.Color.SetColor(System.Drawing.Color.Gray);


                }


                // Llenar los datos
                int index = 1;
                int row = 2; // Comenzar en la fila 3
                foreach (var item in datos)
                {
                    // VALIDO
                    worksheet.Cells[row, 1].Value = index;
                    worksheet.Cells[row, 2].Value = item.convenio.txtConvenio;
                    worksheet.Cells[row, 3].Value = item.convenio.fecInicio;
                    worksheet.Cells[row, 4].Value = item.convenio.fecFinalizacion;
                    worksheet.Cells[row, 5].Value = item.fecEvaluacion;
                    worksheet.Cells[row, 6].Value = item.txtActividadProgramada;
                    worksheet.Cells[row, 7].Value = item.txtActividadEjecutada;
                    worksheet.Cells[row, 8].Value = item.txtProblemaPresentado;
                    worksheet.Cells[row, 9].Value = item.txtPrincipalLogro;
                    worksheet.Cells[row, 10].Value = (item.bitCumpleObjetivo==true?"SI":"NO" );
                    worksheet.Cells[row, 11].Value = item.txtComentarios;
                    worksheet.Cells[row, 12].Value = item.txtSugerencias;
                    // VALIDO

                    row++;
                    index++;
                }

                // FORMATOS DE FECHA
                worksheet.Column(3).Style.Numberformat.Format = "dd/MM/yyyy";
                worksheet.Column(4).Style.Numberformat.Format = "dd/MM/yyyy";
                worksheet.Column(5).Style.Numberformat.Format = "dd/MM/yyyy";


                var dataRange = worksheet.Cells[$"A2:L{row - 1}"];
                dataRange.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                // Ajustar el tamaño de las columnas automáticamente
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                worksheet.Column(2).Width = 90;
                //worksheet.Column(6).Width = 90;
                //worksheet.Column(7).Width = 90;
                //worksheet.Column(8).Width = 90;
                //worksheet.Column(9).Width = 90;

                // Retornar el archivo Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName =  filterData.tipoReporte == 1? $"EVALUACION.xlsx" : $"SEGUIMIENTO.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

        [HttpGet("export-to-excel-mes")]
        public async Task<ActionResult> ExportToExcelMes([FromQuery] EvaluacionAnualReportingQuery filterData)
        {
            //Respuesta rpta = new Respuesta();
            // Obtener datos filtrados de la entidad
            var datos = await _evaluacionAnualService.GetAllExportAsync(filterData);

            if (datos == null || datos.Count() == 0)
            {
                return NotFound("No se encontraron registros para los filtros proporcionados.");
            }

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            // Crear el archivo Excel
            using (var package = new ExcelPackage())
            {
                string wsName = filterData.tipoReporte == 1 ? "Evaluacion" : "Seguimiento";
                var worksheet = package.Workbook.Worksheets.Add(wsName);

                // Encabezado de la tabla
                string[] headers = new string[]
                {
                    "N°","CONVENIO VIGENTE", "FECHA DE INICIO", "FECHA DE TERMINO", "AÑO","MES", "ACTIVIDAD PROGRAMADA",
                    "ACTIVIDAD EJECUTADA","PROBLEMA PRESENTADO", "PRINCIPAL LOGRO", "CUMPLE EL OBJETIVO","CONCLUSIONES","RECOMENDACIONES"
                };

                // Insertar los encabezados en la fila 1
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Aplicar formato a los encabezados
                using (var range = worksheet.Cells["A1:M1"])
                {
                    //range.Style.Font.Bold = true;
                    //range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //range.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#B4C6E7"));

                    //// Aplicar bordes
                    //range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    //range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    range.Style.Font.Bold = true;
                    range.Style.Font.Size = 12;
                    range.Style.HorizontalAlignment = OfficeOpenXml.Style.ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = OfficeOpenXml.Style.ExcelVerticalAlignment.Center;

                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(
                        System.Drawing.Color.FromArgb(180, 198, 231)); // Azul suave

                    range.Style.Border.Top.Style =
                    range.Style.Border.Bottom.Style =
                    range.Style.Border.Left.Style =
                    range.Style.Border.Right.Style =
                        OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                    range.Style.Border.Top.Color.SetColor(System.Drawing.Color.Gray);


                }


                // Llenar los datos
                int index = 1;
                int row = 2; // Comenzar en la fila 3
                foreach (var item in datos)
                {
                    // VALIDO
                    worksheet.Cells[row, 1].Value = index;
                    worksheet.Cells[row, 2].Value = item.convenio.txtConvenio;
                    worksheet.Cells[row, 3].Value = item.convenio.fecInicio;
                    worksheet.Cells[row, 4].Value = item.convenio.fecFinalizacion;
                    worksheet.Cells[row, 5].Value = item.txtAnio;
                    //worksheet.Cells[row, 6].Value = item.txtMes;
                    int mesNumero = int.Parse(item.txtMes);
                    var culturaEs = new CultureInfo("es-PE"); // o "es-ES"
                    string nombreMes = culturaEs.DateTimeFormat.GetMonthName(mesNumero);
                    worksheet.Cells[row, 6].Value = nombreMes.ToUpper();
                    worksheet.Cells[row, 7].Value = item.txtActividadProgramada;
                    worksheet.Cells[row, 8].Value = item.txtActividadEjecutada;
                    worksheet.Cells[row, 9].Value = item.txtProblemaPresentado;
                    worksheet.Cells[row, 10].Value = item.txtPrincipalLogro;
                    worksheet.Cells[row, 11].Value =  (item.bitCumpleObjetivo == true ? "SI" : "NO");
                    worksheet.Cells[row, 12].Value = item.txtComentarios;
                    worksheet.Cells[row, 13].Value = item.txtSugerencias;
                    // VALIDO

                    row++;
                    index++;
                }

                // FORMATOS DE FECHA
                worksheet.Column(3).Style.Numberformat.Format = "dd/MM/yyyy";
                worksheet.Column(4).Style.Numberformat.Format = "dd/MM/yyyy";

                var dataRange = worksheet.Cells[$"A2:M{row - 1}"];
                dataRange.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

                // Ajustar el tamaño de las columnas automáticamente
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                //worksheet.Column(2).Width = 90;
                worksheet.Column(2).Width = 90;
                //worksheet.Column(7).Width = 90;
                //worksheet.Column(8).Width = 90;
                //worksheet.Column(9).Width = 90;
                //worksheet.Column(10).Width = 90;
                //worksheet.Column(2).Style.WrapText = true;
                //worksheet.Column(2).Style.VerticalAlignment =
                //    OfficeOpenXml.Style.ExcelVerticalAlignment.Top;

                // Retornar el archivo Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = filterData.tipoReporte == 1 ? $"EVALUACION.xlsx" : $"SEGUIMIENTO.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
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
