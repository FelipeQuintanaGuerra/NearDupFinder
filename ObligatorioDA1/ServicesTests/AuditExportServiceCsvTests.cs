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
            ";",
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
            ";",
            new List<AuditExportRowDTO> { row });
        ms.Position = 0;
        var result = Encoding.UTF8.GetString(ms.ToArray()).Trim();

        var expected =
            "Fecha;Usuario;Accion;Detalle\n" +
            "2025-01-20T10:30:00;juan@test.com;Crear;Se creó item";

        Assert.AreEqual(expected, result);
    }
}