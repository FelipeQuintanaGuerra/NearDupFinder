using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DTOs;

namespace Services;

public class AuditExportService : IAuditExportService
{
    public Task WriteCsv(
        Stream destination,
        DateTime desde,
        DateTime hasta,
        string? separador,
        List<AuditExportRowDTO> rows)
    {
        var sep = string.IsNullOrEmpty(separador) ? ";" : separador;

        var header = $"Fecha{sep}Usuario{sep}Accion{sep}Detalle";

        var bytes = Encoding.UTF8.GetBytes(header);
        return destination.WriteAsync(bytes, 0, bytes.Length);
    }
}
