using System;
using System.IO;
using System.Text;
using System.Threading.Tasks;

namespace Services;

public class AuditExportService : IAuditExportService
{
    public Task WriteCsv(Stream destination, DateTime desde, DateTime hasta, string? separador)
    {
        var header = "Fecha;Usuario;Accion;Detalle";
        var bytes = Encoding.UTF8.GetBytes(header);
        return destination.WriteAsync(bytes, 0, bytes.Length);
    }

    public Task WriteXlsx(Stream destination, DateTime desde, DateTime hasta)
    {
        throw new NotImplementedException();
    }
}