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

        var sb = new StringBuilder();

        sb.Append($"Fecha{sep}Usuario{sep}Accion{sep}Detalle");

        if (rows.Count > 0)
        {
            var r = rows[0];
            sb.Append("\n");
            sb.Append(
                $"{r.Fecha:yyyy-MM-ddTHH:mm:ss}{sep}{r.Usuario}{sep}{r.Accion}{sep}{r.Detalle}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return destination.WriteAsync(bytes, 0, bytes.Length);
    }
}

