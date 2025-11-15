using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Services;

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
}