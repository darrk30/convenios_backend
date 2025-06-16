using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositorys;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;

namespace wsConvenios.Controllers
{
    [ApiController]
    [Route("api/convenio")]
    public class ConvenioController : ControllerBase
    {
        private readonly IConvenioService _convenioService;

        public ConvenioController(IConvenioService convenioService)
        {
            _convenioService = convenioService;
        }

        [HttpGet]
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync()
        {
            RespuestaResponse rpta = new RespuestaResponse();
            // try
            // {
                var entidad = await _convenioService.GetAllAsync();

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
                var entidad = await _convenioService.GetByIdAsync(id);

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

        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync([FromForm] ConvenioRequest entidadRequest)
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

                entidadRequest.txtArchivoBaseLegal = entidadRequest?.archivo?.FileName;

                string uuidFileName = $"{entidadRequest.uuid}{fileExtension}";

                entidadRequest.txtArchivoBaseLegalRuta = uuidFileName;

                var entidad = await _convenioService.AddAsync(entidadRequest);

                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/base_legal", uuidFileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await entidadRequest.archivo.CopyToAsync(stream);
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



        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, [FromForm] ConvenioRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                if (entidadRequest.archivo != null && entidadRequest.archivo.Length != 0)
                {
                    string fileExtension = Path.GetExtension(entidadRequest.archivo.FileName);
                    //entidadRequest.uuid = Guid.NewGuid();

                    entidadRequest.txtArchivoBaseLegal = entidadRequest?.archivo?.FileName;

                    string uuidFileName = $"{entidadRequest.uuid}{fileExtension}";

                    entidadRequest.txtArchivoBaseLegalRuta = uuidFileName;

                    //var entidad = await _convenioService.AddAsync(entidadRequest);

                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/base_legal", uuidFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await entidadRequest.archivo.CopyToAsync(stream);
                    }
                }


                var entidad = await _convenioService.UpdateAsync(id, entidadRequest);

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


        [HttpDelete("{id}")]
        public async Task<ActionResult<RespuestaResponse>> DeleteAsync(int id)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                await _convenioService.DeleteAsync(id);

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

        [HttpGet("descargar/{uuid}")]
        public async Task<IActionResult> GetDescargaArchivo(Guid uuid)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _convenioService.GetByUuidAsync(uuid);

                //var informe = await _context.InformeEntity.Where(x => x.cvd == cvd).FirstOrDefaultAsync();

                if (entidad == null)
                {
                    rpta.exitoso = false;
                    rpta.respuesta = 2;
                    rpta.mensaje = "Informe no encontrado";
                    return Ok(rpta);
                }

                // Ruta del archivo PDF original
                var archivoPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/base_legal", entidad.txtArchivoBaseLegalRuta);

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
                    FileDownloadName = entidad.txtArchivoBaseLegal // Nombre del archivo descargado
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

        [HttpGet("export-to-excel-resumen")]
        public async Task<ActionResult> ExportToExcelResumen()
        {
            //Respuesta rpta = new Respuesta();
            // Obtener datos filtrados de la entidad
            var datos = await _convenioService.GetAllExportToResumenAsync();

            if (datos == null || datos.Count() == 0)
            {
                return NotFound("No se encontraron registros para los filtros proporcionados.");
            }

            // Crear el archivo Excel
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Seguimiento");

                // Encabezado de la tabla
                worksheet.Cells["A1"].Value = $"N°";
                worksheet.Cells["B1"].Value = $"Fuente Cooperante";
                worksheet.Cells["C1"].Value = $"País-Organismo";
                worksheet.Cells["D1"].Value = "Instrumento de Cooperación";
                worksheet.Cells["E1"].Value = "Denominación";
                worksheet.Cells["F1"].Value = "Objetivo";
                worksheet.Cells["G1"].Value = "Monto de Financiamiento ";
                worksheet.Cells["H1"].Value = "Fecha de inicio";
                worksheet.Cells["I1"].Value = "Fecha de término";
                worksheet.Cells["J1"].Value = "Dependencia Ejecutora";

                // Aplicar formato a los encabezados
                using (var range = worksheet.Cells["A1:J1"])
                {
                    range.Style.Font.Bold = true;
                    //range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                }

                var datosAgrupados = datos
                    .GroupBy(x => x.ideConvenio)
                    .Select(g => new {
                        ideConvenio = g.Key,
                        txtInstitucion = string.Join("; ", g.Select(x => x.txtInstitucion).Distinct()),
                        txtPais = string.Join("; ", g.Select(x => x.txtPais).Distinct()),
                        txtModalidadConvenio = g.First().txtModalidadConvenio,
                        txtConvenio = g.First().txtConvenio,
                        txtObjetivoConvenio = g.First().txtObjetivoConvenio,
                        numAporteMonetario = g.Sum(x => x.numAporteMonetario), // o First() si no se suma
                        fecInicio = g.First().fecInicio,
                        fecFinalizacion = g.First().fecFinalizacion,
                        txtOficina = string.Join("; ", g.Select(x => x.txtOficina).Distinct())
                    })
                    .ToList();

                // Llenar los datos
                int index = 1;
                int row = 2; // Comenzar en la fila 3
                foreach (var item in datosAgrupados)
                {
                    worksheet.Cells[row, 1].Value = index;
                    worksheet.Cells[row, 2].Value = item.txtInstitucion;
                    worksheet.Cells[row, 3].Value = item.txtPais;
                    worksheet.Cells[row, 4].Value = item.txtModalidadConvenio;
                    worksheet.Cells[row, 5].Value = item.txtConvenio;
                    worksheet.Cells[row, 6].Value = item.txtObjetivoConvenio;
                    worksheet.Cells[row, 7].Value = item.numAporteMonetario;
                    worksheet.Cells[row, 8].Value = item.fecInicio;
                    worksheet.Cells[row, 9].Value = item.fecFinalizacion;
                    worksheet.Cells[row, 10].Value = item.txtOficina;
                    row++;
                    index++;
                }

                // Ajustar el tamaño de las columnas automáticamente
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Retornar el archivo Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"CONVENIO_RESUMEN.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

        [HttpGet("export-to-excel")]
        public async Task<ActionResult> ExportToExcel()
        {
            //Respuesta rpta = new Respuesta();
            // Obtener datos filtrados de la entidad
            var datos = await _convenioService.GetAllExportToDetalladoAsync();

            if (datos == null || datos.Count() == 0)
            {
                return NotFound("No se encontraron registros para los filtros proporcionados.");
            }

            // Crear el archivo Excel
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Seguimiento");

                // Encabezado de la tabla
                string[] headers = new string[]
                {
                    "N°", "CONTRAPARTE", "MODALIDAD DE CONVENIO", "PAÍS", "TIPO DE ENTIDAD", "PÚBLICO - PRIVADO", "AÑO",
                    "FECHA DE SUSCRIPCIÓN", "FECHA DE INICIO", "FECHA DE FIN", "RENOVACIÓN AUTOMÁTICA", "PERIODO DE RENOVACIÓN",
                    "FECHA FINAL CONSIDERANDO RENOVACION", "ESTADO SITUACIONAL", "OBJETIVOS", "RUC O SIMILAR",
                    "EJECUTOR ITP", "COORDINADOR DEL ITP", "COORDINADOR DE LA CONTRAPARTE", "ADENDA", "FECHA ADENDA",
                    "APORTE TOTAL SUBVENCIÓN", "APORTE MONETARIO ITP", "APORTE NO MONETARIO ITP", "APORTE TOTAL ITP",
                    "APORTE MONETARIO SOCIOS", "APORTE NO MONETARIO SOCIOS", "TOTAL APORTE SOCIOS", "TOTAL", "OBSERVACIONES"
                };

                // Insertar los encabezados en la fila 1
                for (int i = 0; i < headers.Length; i++)
                {
                    worksheet.Cells[1, i + 1].Value = headers[i];
                }

                // Aplicar formato a los encabezados
                using (var range = worksheet.Cells["A1:J1"])
                {
                    range.Style.Font.Bold = true;
                    //range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    //range.Style.Fill.BackgroundColor.SetColor(System.Drawing.Color.LightBlue);
                }


                // Llenar los datos
                int index = 1;
                int row = 2; // Comenzar en la fila 3
                foreach (var item in datos)
                {
                    worksheet.Cells[row, 1].Value = index;
                    worksheet.Cells[row, 2].Value = item.txtInstitucion;
                    worksheet.Cells[row, 3].Value = item.txtModalidadConvenio;
                    worksheet.Cells[row, 4].Value = item.txtPais;
                    worksheet.Cells[row, 5].Value = item.txtTipoInstitucion;
                    worksheet.Cells[row, 6].Value = item.txtSectorInstitucion;
                    worksheet.Cells[row, 7].Value = item.txtAnio;
                    // worksheet.Cells[row, 8].Value = item.fecSuscripcion;
                    // worksheet.Cells[row, 9].Value = item.fecInicio;
                    // worksheet.Cells[row, 10].Value = item.fecFinalizacion;
                    // worksheet.Cells[row, 11].Value = (item.bitRenovacion == true)?"SI":"NO";
                    // worksheet.Cells[row, 12].Value = item.numPeriodoRenovacionMeses;
                    // worksheet.Cells[row, 13].Value = item.fecFinRenovacion;
                    // worksheet.Cells[row, 14].Value = item.txtEstadoConvenio;
                    // worksheet.Cells[row, 15].Value = item.txtObjetivoConvenio;
                    // worksheet.Cells[row, 16].Value = item.txtRuc;
                    // worksheet.Cells[row, 17].Value = item.txtOficina;
                    // worksheet.Cells[row, 18].Value = item.txtNombresTitular + " " + item.txtApellidosTitular + " " + item.txtTipoCoordinador;
                    // //worksheet.Cells[row, 20].Value = item.txtNombresAlterno + " " + item.txtApellidosAlterno + " " + item.txtTipoCoordinador;
                    // worksheet.Cells[row, 19].Value = item.txtNombres + " " + item.txtCargo + " " + item.txtCorreoElectronico;
                    // // worksheet.Cells[row, 24].Value = item.txtCargo;
                    // // worksheet.Cells[row, 25].Value = item.txtCorreoElectronico;
                    // worksheet.Cells[row, 20].Value = item.txtAdenda;
                    // worksheet.Cells[row, 21].Value = item.fecAdenda;
                    // worksheet.Cells[row, 22].Value = item.numAporteTotalSubvencion;
                    // worksheet.Cells[row, 23].Value = item.numAporteMonetarioItp;
                    // worksheet.Cells[row, 24].Value = item.numAporteNoMonetarioItp;
                    // worksheet.Cells[row, 25].Value = item.numAporteTotalItp;
                    // worksheet.Cells[row, 26].Value = item.numAporteMonetarioSocio;
                    // worksheet.Cells[row, 27].Value = item.numAporteNoMonetarioSocio;
                    // worksheet.Cells[row, 28].Value = item.numAporteTotalSocio;
                    // worksheet.Cells[row, 29].Value = item.numTotal;
                    // worksheet.Cells[row, 30].Value = item.txtObservacion;

                    row++;
                    index++;
                }

                // Ajustar el tamaño de las columnas automáticamente
                worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Retornar el archivo Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"CONVENIO.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
        

    }
}
