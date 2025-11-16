using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using ClosedXML.Excel;


namespace Services;

public class AuditExportService : IAuditExportService
{
    public Task WriteCsv(
        Stream destination,
        DateTime desde,
        DateTime hasta,
        List<AuditExportRowDTO> rows)
    {
        var sep = ";";

        var sb = new StringBuilder();

        sb.Append($"Fecha{sep}Usuario{sep}Accion{sep}Detalle");

        foreach (var r in rows)
        {
            sb.Append("\n");
            sb.Append(
                $"{r.Fecha:yyyy-MM-ddTHH:mm:ss}{sep}{r.Usuario}{sep}{r.Accion}{sep}{r.Detalle}");
        }

        var bytes = Encoding.UTF8.GetBytes(sb.ToString());
        return destination.WriteAsync(bytes, 0, bytes.Length);
    }
    public Task WriteXlsx(
        Stream destination,
        DateTime desde,
        DateTime hasta,
        List<AuditExportRowDTO> rows)
    {
        var bytes = Encoding.UTF8.GetBytes("XLSX");
        return destination.WriteAsync(bytes, 0, bytes.Length);
    }
}


