using Microsoft.AspNetCore.Mvc;
using wsConvenios.Services;
using wsConvenios.Models;
using wsConvenios.Repositories;
using wsConvenios.Context;
using Microsoft.EntityFrameworkCore;
using OfficeOpenXml;
using System.Drawing;
using OfficeOpenXml.Drawing;
using OfficeOpenXml.Style;
using iText.Kernel.Pdf;

using Microsoft.AspNetCore.Mvc;
using MigraDoc.DocumentObjectModel;
using MigraDoc.DocumentObjectModel.Tables;
using MigraDoc.Rendering;
using PdfSharp.Pdf;
using System.IO;
using Microsoft.AspNetCore.Authorization;
using System.Globalization;
using System.ComponentModel;
using System.Runtime.InteropServices.Marshalling;

namespace wsConvenios.Controllers
{
    [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR,CONVENIOS_ROL_COORDINADOR,CONVENIOS_ROL_SUPERVISOR")]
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
        public async Task<ActionResult<RespuestaResponse>> GetAllAsync([FromQuery] ConvenioQuery query)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _convenioService.GetAllAsync(query);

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

        [HttpGet("get-all-by-estado/{ideEstadoConvenio}")]

        public async Task<ActionResult<RespuestaResponse>> GetAllFilterAsync(int ideEstadoConvenio)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidad = await _convenioService.GetAllFilterAsync(ideEstadoConvenio);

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

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpPost]
        public async Task<ActionResult<RespuestaResponse>> AddAsync([FromForm] ConvenioRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                // 1. Validación del archivo solo si ideEstadoConvenio != 4 && ideEstadoConvenio != 5
                if ((entidadRequest.ideEstadoConvenio != 4) && (entidadRequest.ideEstadoConvenio != 5))
                {
                    if (entidadRequest.archivo == null || entidadRequest.archivo.Length == 0)
                    {
                        return BadRequest("Debe adjuntar un archivo PDF.");
                    }
                }

                // 2. Generar UUID del convenio
                entidadRequest.uuid = Guid.NewGuid();

                // Variable para almacenar el nombre final del archivo
                string? uuidFileName = null;

                // 3. Si NO es estado 4 o 5, se procesa el archivo
                if ((entidadRequest.ideEstadoConvenio != 4) && (entidadRequest.ideEstadoConvenio != 5))
                {
                    string fileExtension = Path.GetExtension(entidadRequest.archivo.FileName);

                    entidadRequest.txtArchivoBaseLegal = entidadRequest.archivo.FileName;

                    uuidFileName = $"{entidadRequest.uuid}{fileExtension}";
                    entidadRequest.txtArchivoBaseLegalRuta = uuidFileName;
                }
                
                // 4. Guardar en BD
                var entidad = await _convenioService.AddAsync(entidadRequest);

                // 5. Guardar el archivo físico si corresponde
                if ((entidadRequest.ideEstadoConvenio != 4) && (entidadRequest.ideEstadoConvenio != 5) && uuidFileName != null)
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/base_legal", uuidFileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await entidadRequest.archivo.CopyToAsync(stream);
                    }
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


        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
        [HttpPut("{id}")]
        public async Task<ActionResult<RespuestaResponse>> UpdateAsync(int id, [FromForm] ConvenioRequest entidadRequest)
        {
            RespuestaResponse rpta = new RespuestaResponse();
            try
            {
                var entidadConvenio = await _convenioService.GetByIdAsync(id);

                if (entidadConvenio == null)
                {
                    return NotFound();
                }

                if (entidadRequest.archivo != null && entidadRequest.archivo.Length != 0)
                {
                    string fileExtension = Path.GetExtension(entidadRequest.archivo.FileName);
                    if (entidadConvenio.uuid == null)
                    {
                        entidadRequest.uuid = Guid.NewGuid();
                    }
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

        [Authorize(Roles = "CONVENIOS_ROL_ADMINISTRADOR")]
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
        public async Task<ActionResult> ExportToExcelResumen([FromQuery] ReportingQuery filterData)
        {
            //Respuesta rpta = new Respuesta();
            // Obtener datos filtrados de la entidad
            var datos = await _convenioService.GetAllExportToResumenAsync(filterData);

            if (datos == null || datos.Count() == 0)
            {
                return NotFound("No se encontraron registros para los filtros proporcionados.");
            }


            // Crear el archivo Excel
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Seguimiento");

                // Leer imágenes desde archivos (debes tener la ruta local o como recursos)
                var imageLeftPath = Path.Combine("wwwroot", "img", "logo-produce.png"); //Image.FromFile("wwwroot/img/minprod.png");  // ejemplo
                var imageRightPath = Path.Combine("wwwroot", "img", "login-itp.png");

                // Insertar imagen izquierda
                using (var imageLeft = System.Drawing.Image.FromFile(imageLeftPath))
                {
                    var pictureLeft = worksheet.Drawings.AddPicture("LogoLeft", imageLeftPath);
                    pictureLeft.SetPosition(0, 0, 1, 3); // Fila 1, Columna B (índice base 0)
                    pictureLeft.SetSize(50);
                }


                // Insertar imagen derecha
                using (var imageRight = System.Drawing.Image.FromFile(imageRightPath))
                {
                    var pictureRight = worksheet.Drawings.AddPicture("LogoRight", imageRightPath);
                    pictureRight.SetPosition(0, 0, 9, 0); // Fila 1, Columna B (índice base 0)
                    pictureRight.SetSize(20);
                }


                worksheet.Cells["D1:I2"].Merge = true;
                worksheet.Cells["D1"].Value = "Instrumentos de Cooperación Técnica Internacional del Instituto Tecnológico de la Producción (ITP)";
                worksheet.Cells["D1"].Style.Font.Size = 12;
                worksheet.Cells["D1"].Style.Font.Name = "Segoe UI";
                worksheet.Cells["D1"].Style.WrapText = true;
                worksheet.Cells["D1"].Style.Font.Bold = true;
                worksheet.Cells["D1"].Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                worksheet.Cells["D1"].Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                worksheet.Row(1).Height = 26.5;
                worksheet.Row(2).Height = 9.25;



                // Encabezado de la tabla
                worksheet.Cells["A3"].Value = $"N°";
                worksheet.Cells["B3"].Value = $"Fuentes Cooperantes";
                worksheet.Cells["C3"].Value = $"Paises Organismos";
                worksheet.Cells["D3"].Value = "Tipo de Convenio";
                worksheet.Cells["E3"].Value = "Denominación";
                worksheet.Cells["F3"].Value = "Objetivos";
                worksheet.Cells["G3"].Value = "Monto de Financiamiento";
                worksheet.Cells["H3"].Value = "Fecha de Inicio";
                worksheet.Cells["I3"].Value = "Fecha de Término";
                worksheet.Cells["J3"].Value = "Dependencia Ejecutora";

                // Aplicar formato a los encabezados
                using (var range = worksheet.Cells["A3:J3"])
                {
                    range.Style.Font.Name = "Segoe UI";
                    range.Style.Font.Size = 11; // opcional
                    range.Style.Font.Bold = true;
                    range.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#666666"));

                    range.Style.WrapText = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#B4C6E7"));
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;


                    // Aplicar bordes
                    range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }

                // 👉 Establecer altura de fila cabecera
                worksheet.Row(3).Height = 33;

                // ✅ 3. Establecer ancho fijo por columna
                worksheet.Column(1).Width = 6;   // A: N°
                worksheet.Column(2).Width = 15;  // B: Fuentes Cooperantes
                worksheet.Column(3).Width = 15;  // C: Países Organismos
                worksheet.Column(4).Width = 20;  // Modalidad de Convenio
                worksheet.Column(5).Width = 35;  // Denominación
                worksheet.Column(6).Width = 45;  // Objetivos
                worksheet.Column(7).Width = 20;  // Monto de Financiamiento
                worksheet.Column(8).Width = 15;  // Fecha de Inicio
                worksheet.Column(9).Width = 15;  // Fecha de Término
                worksheet.Column(10).Width = 20; // Dependencia Ejecutora

                worksheet.Column(5).Style.WrapText = false;
                worksheet.Column(6).Style.WrapText = false;

                var datosAgrupados = datos
                    .GroupBy(x => x.ideConvenio)
                    .Select(g => new
                    {
                        ideConvenio = g.Key,
                        txtInstitucion = string.Join("; ", g.Select(x => x.txtInstitucion).Distinct()),
                        txtPais = string.Join("; ", g.Select(x => x.txtPais).Distinct()),
                        txtTipoConvenio = g.First().txtTipoConvenio,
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
                int row = 4; // Comenzar en la fila 3
                foreach (var item in datosAgrupados)
                {
                    worksheet.Cells[row, 1].Value = index;
                    worksheet.Cells[row, 2].Value = item.txtInstitucion;
                    worksheet.Cells[row, 3].Value = item.txtPais;
                    worksheet.Cells[row, 4].Value = item.txtTipoConvenio;
                    worksheet.Cells[row, 5].Value = item.txtConvenio;
                    worksheet.Cells[row, 6].Value = item.txtObjetivoConvenio;
                    worksheet.Cells[row, 7].Value = item.numAporteMonetario;
                    worksheet.Cells[row, 8].Value = item.fecInicio;
                    worksheet.Cells[row, 9].Value = item.fecFinalizacion;
                    worksheet.Cells[row, 10].Value = item.txtOficina;

                    using (var range = worksheet.Cells[$"A{row}:J{row}"])
                    {
                        range.Style.Font.Name = "Segoe UI";
                        range.Style.Font.Size = 10; // opcional

                        range.Style.WrapText = true;
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                    }


                    row++;
                    index++;
                }


                //worksheet.Cells[$"A4:J{row - 1}"].AutoFitColumns();
                // Ajustar el tamaño de las columnas automáticamente
                //worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Retornar el archivo Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"CONVENIO_RESUMEN.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }

        [HttpGet("export-to-pdf-resumen")]
        public IActionResult ExportToPdfResumen([FromQuery] ReportingQuery filterData)
        {
            var datos = _convenioService.GetAllExportToResumenAsync(filterData).Result;
            if (datos == null || !datos.Any())
                return NotFound("No se encontraron registros.");

            var document = new Document();
            var section = document.AddSection();
            section.PageSetup.TopMargin = Unit.FromCentimeter(1.5);
            section.PageSetup.Orientation = Orientation.Landscape;
            // Logos
            var leftImagePath = Path.Combine("wwwroot", "img", "logo-produce.png");
            var rightImagePath = Path.Combine("wwwroot", "img", "login-itp.png");

            // Tabla de 3 columnas
            var headerTable = section.AddTable();
            headerTable.Rows.LeftIndent = 0;
            headerTable.Format.Alignment = ParagraphAlignment.Center;
            headerTable.Borders.Width = 0;

            headerTable.AddColumn(Unit.FromCentimeter(4));  // Logo izquierdo
            headerTable.AddColumn(Unit.FromCentimeter(19)); // Título centrado
            headerTable.AddColumn(Unit.FromCentimeter(4));  // Logo derecho

            var row0 = headerTable.AddRow();
            row0.TopPadding = Unit.FromCentimeter(0.3);
            row0.BottomPadding = Unit.FromCentimeter(0.3);
            row0.Cells[1].Format.Alignment = ParagraphAlignment.Center;
            // Logo izquierdo
            if (System.IO.File.Exists(leftImagePath))
            {
                var leftImg = row0.Cells[0].AddImage(leftImagePath);
                leftImg.LockAspectRatio = true;
                leftImg.Width = Unit.FromCentimeter(6);
            }

            // Título
            var titulo = row0.Cells[1].AddParagraph("Instrumentos de Cooperación Técnica Internacional del\nInstituto Tecnológico de la Producción (ITP)");
            titulo.Format.Font.Size = 11;
            titulo.Format.Font.Bold = true;
            titulo.Format.Alignment = ParagraphAlignment.Center;
            titulo.Format.SpaceBefore = 0;
            titulo.Format.SpaceAfter = 0;

            // Logo derecho
            if (System.IO.File.Exists(rightImagePath))
            {
                var rightImg = row0.Cells[2].AddImage(rightImagePath);
                rightImg.LockAspectRatio = true;
                rightImg.Width = Unit.FromCentimeter(2);
            }


                

            section.AddParagraph("\n");

            // Tabla
            var table = section.AddTable();
            string[] headers = {
                "N°", "Fuentes Cooperantes", "Países Organismos", "Tipo de Convenio",
                "Denominación", "Objetivos", "Monto de Financiamiento", "Fecha de Inicio", "Fecha de Término", "Dependencia Ejecutora"
            };

            double[] colWidths = { 1.3, 2.1, 2.1, 3, 4, 4, 2.5, 2.5, 2.5, 3 };

            foreach (var width in colWidths)
                table.AddColumn(Unit.FromCentimeter(width));

            var header = table.AddRow();
            header.Shading.Color = Colors.LightBlue;
            header.Format.Font.Bold = true;
            header.Format.Font.Color = Colors.Black;
            header.Format.Alignment = ParagraphAlignment.Center;
            header.Format.Font.Size = 8.5;
            header.Borders.Width = 0.5;
            header.Borders.Color = Colors.Black;

            for (int i = 0; i < headers.Length; i++)
                header.Cells[i].AddParagraph(headers[i]);

            int index = 1;
            var agrupado = datos.GroupBy(x => x.ideConvenio).Select(g => new
            {
                ideConvenio = g.Key,
                txtInstitucion = string.Join("; ", g.Select(x => x.txtInstitucion).Distinct()),
                txtPais = string.Join("; ", g.Select(x => x.txtPais).Distinct()),
                txtTipoConvenio = g.First().txtTipoConvenio,
                txtConvenio = g.First().txtConvenio,
                txtObjetivoConvenio = g.First().txtObjetivoConvenio,
                numAporteMonetario = g.Sum(x => x.numAporteMonetario),
                fecInicio = g.First().fecInicio,
                fecFinalizacion = g.First().fecFinalizacion,
                txtOficina = string.Join("; ", g.Select(x => x.txtOficina).Distinct())
            });

            foreach (var item in agrupado)
            {
                var row = table.AddRow();
                row.Format.Font.Size = 6.5;
                row.Borders.Width = 0.5;
                row.Borders.Color = Colors.Black;
    
                row.Cells[0].AddParagraph(index.ToString());
                row.Cells[1].AddParagraph(item.txtInstitucion?? "");
                row.Cells[2].AddParagraph(item.txtPais?? "");
                row.Cells[3].AddParagraph(item.txtTipoConvenio?? "");
                row.Cells[4].AddParagraph(item.txtConvenio?? "");
                row.Cells[5].AddParagraph(item.txtObjetivoConvenio?? "");
                row.Cells[6].AddParagraph(item.numAporteMonetario.ToString());
                row.Cells[7].AddParagraph(item.fecInicio ?? "");
                row.Cells[8].AddParagraph(item.fecFinalizacion ?? "");
                row.Cells[9].AddParagraph(item.txtOficina?? "");
                index++;
            }

            // Renderizar
            var pdfRenderer = new PdfDocumentRenderer(unicode: true)
            {
                Document = document
            };
            pdfRenderer.RenderDocument();

            var stream = new MemoryStream();
            pdfRenderer.PdfDocument.Save(stream, false);
            stream.Position = 0;

            return File(stream, "application/pdf", "CONVENIO_RESUMEN.pdf");
        }

        [HttpGet("export-to-excel")]
        public async Task<ActionResult> ExportToExcel([FromQuery] ReportingQuery filterData)
        {
            //Respuesta rpta = new Respuesta();
            // Obtener datos filtrados de la entidad
            var datos = await _convenioService.GetAllExportToDetalladoAsync(filterData);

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
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#B4C6E7"));

                    // Aplicar bordes
                    range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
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

                var dataRange = worksheet.Cells[$"A2:J{row - 1}"];
                dataRange.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                dataRange.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;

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

        [HttpGet("export-en-gestion-to-excel-resumen")]
        public async Task<ActionResult> ExportEnGestionToExcelResumen([FromQuery] ReportingQuery filterData)
        {
            filterData.ideEstadoConvenio = 4; // Solo obtengo los convenios que tiene estado en gestion

            // Obtener datos filtrados de la entidad
            var datos = await _convenioService.GetAllEnGestionToResumenAsync(filterData);

            if (datos == null || datos.Count() == 0)
            {
                return NotFound("No se encontraron registros para los filtros proporcionados.");
            }

            ExcelPackage.LicenseContext = OfficeOpenXml.LicenseContext.NonCommercial;

            // Crear el archivo Excel
            using (var package = new ExcelPackage())
            {
                var worksheet = package.Workbook.Worksheets.Add("Seguimiento");

                // Leer imágenes desde archivos (debes tener la ruta local o como recursos)
                var imageLeftPath = Path.Combine("wwwroot", "img", "logo-produce.png"); //Image.FromFile("wwwroot/img/minprod.png");  // ejemplo
                var imageRightPath = Path.Combine("wwwroot", "img", "login-itp.png");

                // Insertar imagen izquierda
                using (var imageLeft = System.Drawing.Image.FromFile(imageLeftPath))
                {
                    var pictureLeft = worksheet.Drawings.AddPicture("LogoLeft", imageLeftPath);
                    pictureLeft.SetPosition(0, 0, 1, 3); // Fila 1, Columna B (índice base 0)
                    pictureLeft.SetSize(50);
                }


                // Insertar imagen derecha
                using (var imageRight = System.Drawing.Image.FromFile(imageRightPath))
                {
                    var pictureRight = worksheet.Drawings.AddPicture("LogoRight", imageRightPath);
                    pictureRight.SetPosition(0, 0, 9, 0); // Fila 1, Columna B (índice base 0)
                    pictureRight.SetSize(20);
                }


                worksheet.Cells["A3:G3"].Merge = true;
                worksheet.Cells["A3"].Value = "DATOS DEL CONVENIO";
                worksheet.Row(1).Height = 26.5;
                worksheet.Row(2).Height = 9.25;

                worksheet.Cells["H3:M3"].Merge = true;
                worksheet.Cells["H3"].Value = "INICIO DE SOLICITUD";

                worksheet.Cells["N3:R3"].Merge = true;
                worksheet.Cells["N3"].Value = "UBICACIÓN ACTUAL";

                // Encabezado de la tabla
                worksheet.Cells["A4"].Value = $"TIPO DE CONVENIO\r\n(DESPLEGABLE MARCO, ESPECÍFICO, COLABORACIÓN Y EQUIVALENTE)\r\n";
                worksheet.Cells["B4"].Value = $"CONTRAPARTE";
                worksheet.Cells["C4"].Value = $"CONVENIO";
                worksheet.Cells["D4"].Value = "OBJETO";
                worksheet.Cells["E4"].Value = "ETAPA";
                worksheet.Cells["F4"].Value = "ACTIVIDAD";
                worksheet.Cells["G4"].Value = "RESPONSABLE OPPM";
                worksheet.Cells["H4"].Value = "N° EXPEDIENTE";
                worksheet.Cells["I4"].Value = "TIPO DE DOCUMENTO";
                worksheet.Cells["J4"].Value = "N° DOCUMENTO INICIAL DE SOLICITUD DE CONVENIO";
                worksheet.Cells["K4"].Value = "FECHA DE INGRESO DE SOLICITUD";
                worksheet.Cells["L4"].Value = "TIEMPO TRANSCURRIDO (DÍAS desde ingreso de solicitud)";//Agregado por Alejandro
                worksheet.Cells["M4"].Value = "ÓRGANO PROPONENTE";
                worksheet.Cells["N4"].Value = "ÁREA DONDE SE ENCUENTRA";
                worksheet.Cells["O4"].Value = "TIPO DE DOCUMENTO";
                worksheet.Cells["P4"].Value = "N° DOCUMENTO DE RECEPCIÓN";
                worksheet.Cells["Q4"].Value = "FECHA DE RECEPCIÓN";
                worksheet.Cells["R4"].Value = "TIEMPO TRANSCURRIDO (DÍAS desde que se lo remitieron)";



                // Aplicar formato a los encabezados
                using (var range = worksheet.Cells["A3:R4"])
                {
                    range.Style.Font.Name = "Segoe UI";
                    range.Style.Font.Size = 11; // opcional
                    range.Style.Font.Bold = true;
                    range.Style.Font.Color.SetColor(ColorTranslator.FromHtml("#666666"));

                    range.Style.WrapText = true;
                    range.Style.Fill.PatternType = OfficeOpenXml.Style.ExcelFillStyle.Solid;
                    range.Style.Fill.BackgroundColor.SetColor(System.Drawing.ColorTranslator.FromHtml("#E0F7FA"));
                    range.Style.HorizontalAlignment = ExcelHorizontalAlignment.Center;
                    range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;


                    // Aplicar bordes
                    range.Style.Border.Top.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Bottom.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Left.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                    range.Style.Border.Right.Style = OfficeOpenXml.Style.ExcelBorderStyle.Thin;
                }

                // 👉 Establecer altura de fila cabecera
                worksheet.Row(3).Height = 33;

                // ✅ 3. Establecer ancho fijo por columna
                worksheet.Column(1).Width = 16.29;  // Tipo de Convenio
                worksheet.Column(2).Width = 18.29;  // Contraparte
                worksheet.Column(3).Width = 24.71;  // Convenio
                worksheet.Column(4).Width = 69.29;  // Objeto
                worksheet.Column(5).Width = 24.71;  // Etapa
                worksheet.Column(6).Width = 24.71;  // Actividad
                worksheet.Column(7).Width = 24.71;  // Encargado OPPM
                worksheet.Column(8).Width = 17.71;  // N Expediente
                worksheet.Column(9).Width = 21;  // Tipo de Documento
                worksheet.Column(10).Width = 21;  // N documento Inicial
                worksheet.Column(11).Width = 21; // Fecha Ingreso Solicitud
                worksheet.Column(12).Width = 14.43; // Tiempo transcurrido desde inicio
                worksheet.Column(13).Width = 21; // Organo Proponente
                worksheet.Column(14).Width = 18.43; // Area donde se encuentra
                worksheet.Column(15).Width = 21;  // Tipo de Documento
                worksheet.Column(13).Width = 23.14; // N documento recepcion
                worksheet.Column(14).Width = 14.43; // Fecha de recepcion actual
                worksheet.Column(15).Width = 14.43; // Tiempo transcurido actual

                var responsablesOPPM = new List<string> { "Ana Toledo", "Evelyn de Almeida", "Ivan Vasquez", "Maria del Carmen Cerpa", "Maria Galan", "Daniela Matos" };
                                                                    
                var datosAgrupados = datos
                    .GroupBy(x => x.ideConvenio)
                    .Select(g => new
                    {
                        ideConvenio = g.Key,
                        txtTipoConvenio = g.First().txtTipoConvenio,
                        txtInstitucion = string.Join("; ", g.Select(x => x.txtInstitucion).Distinct()),
                        txtConvenio = g.First().txtConvenio,
                        txtObjetivoConvenio = g.First().txtObjetivoConvenio,
                        txtEtapaEnGestion = g.First().txtEtapaEnGestion,
                        txtActividadEnGestion = g.First().txtActividadEnGestion,
                        txtResponsableOPPM = responsablesOPPM.ElementAtOrDefault((g.First().ideResponsableOPPM - 1) ?? (-1)),
                        txtExpediente = string.Join("; ", g.Select(x => x.txtExpediente).Distinct()),
                        txtTipoDocumentoInicial = g.OrderBy(x => x.fecEmisionDatetime).Select(x => x.txtTipoDocumento).First(),
                        txtNumeroDocumentoInicial = g.OrderBy(x => x.fecEmisionDatetime).Select(x => x.txtNumeroDocumento).First(),
                        txtFechaEmisionDocumentoInicial = g.OrderBy(x => x.fecEmisionDatetime).Select(x => x.fecEmision).First(),
                        txtAreaActual = g.OrderByDescending(x => x.fecEmisionDatetime).Select(x => x.txtDependencia).First(),
                        txtTipoDocumentoActual = g.OrderByDescending(x => x.fecEmisionDatetime).Select(x => x.txtTipoDocumento).First(),
                        txtNumeroDocumentoActual = g.OrderByDescending(x => x.fecEmisionDatetime).Select(x => x.txtNumeroDocumento).First(),
                        txtFechaEmisionDocumentoActual = g.OrderByDescending(x => x.fecEmisionDatetime).Select(x => x.fecEmision).First(),
                        txtOrganoProponente = string.Join("; ", g.Select(x => x.txtOrganoProponente).Distinct())
                    })
                    .ToList();

                // Llenar los datos
                int row = 5;
                foreach (var item in datosAgrupados)
                {
                    worksheet.Cells[row, 1].Value = item.txtTipoConvenio ?? "";
                    worksheet.Cells[row, 2].Value = item.txtInstitucion ?? "";
                    worksheet.Cells[row, 3].Value = item.txtConvenio ?? "";
                    worksheet.Cells[row, 4].Value = item.txtObjetivoConvenio ?? "";
                    worksheet.Cells[row, 5].Value = item.txtEtapaEnGestion ?? "";
                    worksheet.Cells[row, 6].Value = item.txtActividadEnGestion ?? "";
                    worksheet.Cells[row, 7].Value = item.txtResponsableOPPM ?? "";
                    worksheet.Cells[row, 8].Value = item.txtExpediente ?? "";
                    worksheet.Cells[row, 9].Value = item.txtTipoDocumentoInicial ?? "";
                    worksheet.Cells[row, 10].Value = item.txtNumeroDocumentoInicial ?? "";
                    worksheet.Cells[row, 11].Value = item.txtFechaEmisionDocumentoInicial ?? "";

                    if (DateTime.TryParseExact(item.txtFechaEmisionDocumentoInicial, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaDocInicial))
                    {
                        worksheet.Cells[row, 12].Value = Convert.ToInt32((DateTime.Now - fechaDocInicial).TotalDays);
                    }
                    
                    worksheet.Cells[row, 13].Value = item.txtOrganoProponente ?? "";
                    worksheet.Cells[row, 14].Value = item.txtAreaActual ?? "";
                    worksheet.Cells[row, 15].Value = item.txtTipoDocumentoActual ?? "";
                    worksheet.Cells[row, 16].Value = item.txtNumeroDocumentoActual ?? "";
                    worksheet.Cells[row, 17].Value = item.txtFechaEmisionDocumentoActual ?? "";

                    if (DateTime.TryParseExact(item.txtFechaEmisionDocumentoActual, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime fechaDocActual))
                    {
                        worksheet.Cells[row, 18].Value = Convert.ToInt32((DateTime.Now - fechaDocActual).TotalDays);
                    }

                    using (var range = worksheet.Cells[$"A{row}:R{row}"])
                    {
                        range.Style.Font.Name = "Segoe UI";
                        range.Style.Font.Size = 10; // opcional

                        range.Style.WrapText = true;
                        range.Style.Border.Top.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Bottom.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Left.Style = ExcelBorderStyle.Thin;
                        range.Style.Border.Right.Style = ExcelBorderStyle.Thin;
                        range.Style.VerticalAlignment = ExcelVerticalAlignment.Center;
                    }


                    row++;
                }


                //worksheet.Cells[$"A4:J{row - 1}"].AutoFitColumns();
                // Ajustar el tamaño de las columnas automáticamente
                //worksheet.Cells[worksheet.Dimension.Address].AutoFitColumns();

                // Retornar el archivo Excel
                var stream = new MemoryStream();
                package.SaveAs(stream);
                stream.Position = 0;

                string excelName = $"CONVENIO_RESUMEN_EN_GESTION.xlsx";
                return File(stream, "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", excelName);
            }
        }
    }
}
