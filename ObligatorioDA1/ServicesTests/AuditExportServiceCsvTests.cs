using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services;
using ClosedXML.Excel;


namespace ServicesTests;

[TestClass]
public class AuditExportServiceCsvTests
{
    [TestMethod]
    public async Task WriteCsv_ShouldWriteHeader()
    {
        var service = new AuditExportService();
        using var ms = new MemoryStream();

        await service.WriteCsv(
            ms,
            DateTime.Now,
            DateTime.Now,
            new List<AuditExportRowDTO>());

        ms.Position = 0;
        var result = Encoding.UTF8.GetString(ms.ToArray()).Trim();

        Assert.AreEqual("Fecha;Usuario;Accion;Detalle", result);
    }

    [TestMethod]
    public async Task WriteCsv_ShouldWriteOneDataRow()
    {
        var service = new AuditExportService();
        using var ms = new MemoryStream();

        var fecha = new DateTime(2025, 1, 20, 10, 30, 0);
        var row = new AuditExportRowDTO
        {
            Fecha = fecha,
            Usuario = "juan@test.com",
            Accion = "Crear",
            Detalle = "Se creó item"
        };

        await service.WriteCsv(
            ms,
            DateTime.MinValue,
            DateTime.MaxValue,
            new List<AuditExportRowDTO> { row });
        ms.Position = 0;
        var result = Encoding.UTF8.GetString(ms.ToArray()).Trim();

        var expected =
            "Fecha;Usuario;Accion;Detalle\n" +
            "2025-01-20T10:30:00;juan@test.com;Crear;Se creó item";

        Assert.AreEqual(expected, result);
    }
    
    [TestMethod]
    public async Task WriteCsv_ShouldWriteMultipleDataRows()
    {
        var service = new AuditExportService();
        using var ms = new MemoryStream();

        var fecha1 = new DateTime(2025, 1, 20, 10, 30, 0);
        var fecha2 = new DateTime(2025, 1, 21, 11, 0, 0);

        var row1 = new AuditExportRowDTO
        {
            Fecha = fecha1,
            Usuario = "juan@test.com",
            Accion = "Crear",
            Detalle = "Se creó item A"
        };

        var row2 = new AuditExportRowDTO
        {
            Fecha = fecha2,
            Usuario = "maria@test.com",
            Accion = "Actualizar",
            Detalle = "Se actualizó item B"
        };

        var rows = new List<AuditExportRowDTO> { row1, row2 };

        await service.WriteCsv(
            ms,
            DateTime.MinValue,
            DateTime.MaxValue,
            rows);

        ms.Position = 0;
        var result = Encoding.UTF8.GetString(ms.ToArray()).Trim();

        var expected =
            "Fecha;Usuario;Accion;Detalle\n" +
            "2025-01-20T10:30:00;juan@test.com;Crear;Se creó item A\n" +
            "2025-01-21T11:00:00;maria@test.com;Actualizar;Se actualizó item B";

        Assert.AreEqual(expected, result);
    }
    [TestMethod]
    public async Task WriteXlsx_ShouldWriteNonEmptyFile()
    {
        var service = new AuditExportService();
        using var ms = new MemoryStream();

        var fecha = new DateTime(2025, 1, 20, 10, 30, 0);
        var rows = new List<AuditExportRowDTO>
        {
            new AuditExportRowDTO
            {
                Fecha = fecha,
                Usuario = "juan@test.com",
                Accion = "Crear",
                Detalle = "Se creó item"
            }
        };
        
        await service.WriteXlsx(ms, DateTime.MinValue, DateTime.MaxValue, rows);

        Assert.IsTrue(ms.Length > 0, "El archivo XLSX generado no debería estar vacío.");
    }
    [TestMethod]
    public async Task WriteXlsx_ShouldWriteHeaderAndRowsCorrectly()
    {
        var service = new AuditExportService();
        using var ms = new MemoryStream();

        var fecha1 = new DateTime(2025, 1, 20, 10, 30, 0);
        var fecha2 = new DateTime(2025, 1, 21, 11, 0, 0);

        var rows = new List<AuditExportRowDTO>
        {
            new AuditExportRowDTO
            {
                Fecha = fecha1,
                Usuario = "juan@test.com",
                Accion = "Crear",
                Detalle = "Se creó item A"
            },
            new AuditExportRowDTO
            {
                Fecha = fecha2,
                Usuario = "maria@test.com",
                Accion = "Actualizar",
                Detalle = "Se actualizó item B"
            }
        };
        
        await service.WriteXlsx(ms, DateTime.MinValue, DateTime.MaxValue, rows);
        ms.Position = 0;

        using var workbook = new XLWorkbook(ms);
        var ws = workbook.Worksheet(1);

        Assert.AreEqual("Fecha",   ws.Cell(1, 1).GetString());
        Assert.AreEqual("Usuario", ws.Cell(1, 2).GetString());
        Assert.AreEqual("Accion",  ws.Cell(1, 3).GetString());
        Assert.AreEqual("Detalle", ws.Cell(1, 4).GetString());

        Assert.AreEqual(fecha1,   ws.Cell(2, 1).GetDateTime());
        Assert.AreEqual("juan@test.com", ws.Cell(2, 2).GetString());
        Assert.AreEqual("Crear",  ws.Cell(2, 3).GetString());
        Assert.AreEqual("Se creó item A", ws.Cell(2, 4).GetString());

        Assert.AreEqual(fecha2,   ws.Cell(3, 1).GetDateTime());
        Assert.AreEqual("maria@test.com", ws.Cell(3, 2).GetString());
        Assert.AreEqual("Actualizar",  ws.Cell(3, 3).GetString());
        Assert.AreEqual("Se actualizó item B", ws.Cell(3, 4).GetString());
    }
    [TestMethod]
    public void ParseLog_ShouldConvertLogStringToDTO()
    {
        var service = new AuditExportService();

        string log = 
            "[2025-02-20T21:03:44.8180134Z] Usuario: Juan | Roles: Revisor de Catálogo | Operacion: Alta de catalogo | Detalle de prueba";

        var rows = service.BuildRowsFromLogs(new List<string> { log });
        var dto = rows[0];

        Assert.AreEqual(2025, dto.Fecha.Year);
        Assert.AreEqual(2,    dto.Fecha.Month);
        Assert.AreEqual(20,   dto.Fecha.Day);
        Assert.AreEqual(21,   dto.Fecha.Hour);
        Assert.AreEqual(3,    dto.Fecha.Minute);
        Assert.AreEqual(44,   dto.Fecha.Second);    
        Assert.AreEqual("Juan", dto.Usuario);
        Assert.AreEqual("Alta de catalogo", dto.Accion);
        Assert.AreEqual("Detalle de prueba", dto.Detalle);
    }
  [TestMethod]
    public async Task BuildCsvFileAsync_ShouldGenerateCsvWithHeaderAndRow()
    {
        var service = new AuditExportService();
        
        string log =
            "[2025-02-20T21:03:44.0000000Z] Usuario: Felipe | Roles: Revisor de Catálogo | Operacion: Alta de catalogo | Detalle de prueba";

        var logs = new List<string> { log };

        var desde = new DateTime(2025, 2, 20, 0, 0, 0, DateTimeKind.Utc);
        var hasta = new DateTime(2025, 2, 20, 23, 59, 59, DateTimeKind.Utc);

        byte[] bytes = await service.BuildCsvFileAsync(logs, desde, hasta);
        string csv = Encoding.UTF8.GetString(bytes);
        string[] lines = csv.Split('\n', StringSplitOptions.RemoveEmptyEntries);

        Assert.IsTrue(bytes.Length > 0, "El CSV generado no debería estar vacío.");
        Assert.IsTrue(lines.Length >= 2, "El CSV debería tener al menos header + 1 fila.");

        string header = lines[0].TrimEnd('\r');
        Assert.AreEqual("Fecha;Usuario;Accion;Detalle", header);

        string row = lines[1].TrimEnd('\r');
        Assert.IsTrue(row.Contains("2025-02-20T21:03:44"), "La fila debería contener la fecha formateada.");
        Assert.IsTrue(row.Contains("Felipe"), "La fila debería contener el usuario.");
        Assert.IsTrue(row.Contains("Alta de catalogo"), "La fila debería contener la acción.");
        Assert.IsTrue(row.Contains("Detalle de prueba"), "La fila debería contener el detalle.");
    }
    
  [TestMethod]
    public async Task BuildXlsxFileAsync_ShouldGenerateXlsxWithHeaderAndRow()
    {
        var service = new AuditExportService();

        string log =
            "[2025-02-20T21:03:44.0000000Z] Usuario: Felipe | Roles: Revisor de Catálogo | Operacion: Alta de catalogo | Detalle de prueba";

        var logs = new List<string> { log };

        var desde = new DateTime(2025, 2, 20, 0, 0, 0, DateTimeKind.Utc);
        var hasta = new DateTime(2025, 2, 20, 23, 59, 59, DateTimeKind.Utc);

        byte[] bytes = await service.BuildXlsxFileAsync(logs, desde, hasta);

        Assert.IsTrue(bytes.Length > 0, "El XLSX generado no debería estar vacío.");

        using var ms = new MemoryStream(bytes);
        using var workbook = new XLWorkbook(ms);
        var ws = workbook.Worksheet(1);

        Assert.AreEqual("Fecha",   ws.Cell(1, 1).GetString());
        Assert.AreEqual("Usuario", ws.Cell(1, 2).GetString());
        Assert.AreEqual("Accion",  ws.Cell(1, 3).GetString());
        Assert.AreEqual("Detalle", ws.Cell(1, 4).GetString());

        var fechaCell = ws.Cell(2, 1).GetDateTime();
        Assert.AreEqual(2025, fechaCell.Year);
        Assert.AreEqual(2,    fechaCell.Month);
        Assert.AreEqual(20,   fechaCell.Day);
        Assert.AreEqual(21,   fechaCell.Hour);
        Assert.AreEqual(3,    fechaCell.Minute);

        Assert.AreEqual("Felipe",            ws.Cell(2, 2).GetString());
        Assert.AreEqual("Alta de catalogo",  ws.Cell(2, 3).GetString());
        Assert.AreEqual("Detalle de prueba", ws.Cell(2, 4).GetString());
    }
}