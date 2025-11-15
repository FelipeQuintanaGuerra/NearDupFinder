using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;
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

        await service.WriteCsv(ms, DateTime.Now, DateTime.Now, ";");
        ms.Position = 0;

        var result = Encoding.UTF8.GetString(ms.ToArray()).Trim();

        Assert.AreEqual("Fecha;Usuario;Accion;Detalle", result);
    }
}