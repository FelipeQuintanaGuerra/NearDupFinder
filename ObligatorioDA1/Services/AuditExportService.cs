using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using DTOs;
using ClosedXML.Excel;
using System.Linq;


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
        using var workbook = new XLWorkbook();
        var ws = workbook.AddWorksheet("Auditorias");

        ws.Cell(1, 1).Value = "Fecha";
        ws.Cell(1, 2).Value = "Usuario";
        ws.Cell(1, 3).Value = "Accion";
        ws.Cell(1, 4).Value = "Detalle";

        var rowIndex = 2;
        foreach (var r in rows)
        {
            ws.Cell(rowIndex, 1).Value = r.Fecha;
            ws.Cell(rowIndex, 2).Value = r.Usuario;
            ws.Cell(rowIndex, 3).Value = r.Accion;
            ws.Cell(rowIndex, 4).Value = r.Detalle;
            rowIndex++;
        }

        ws.Columns().AdjustToContents();

        workbook.SaveAs(destination);

        return Task.CompletedTask;
    }
    public List<AuditExportRowDTO> BuildRowsFromLogs(List<string> logs)
    {
        return logs.Select(ParseLogToDTO).ToList();
    }
    private AuditExportRowDTO ParseLogToDTO(string log)
    {
        int start = log.IndexOf('[') + 1;
        int end   = log.IndexOf(']');
        string ts = log.Substring(start, end - start);
        DateTime fecha = DateTime.Parse(ts, null, System.Globalization.DateTimeStyles.RoundtripKind);

        string usuario = ExtraerCampo(log, "Usuario: ", " |");

        string accion = ExtraerCampo(log, "Operacion: ", " |");

        int lastPipe = log.LastIndexOf("| ");
        string detalle = log.Substring(lastPipe + 2);

        return new AuditExportRowDTO
        {
            Fecha = fecha,
            Usuario = usuario,
            Accion = accion,
            Detalle = detalle
        };
    }

    private string ExtraerCampo(string texto, string inicio, string fin)
    {
        int i = texto.IndexOf(inicio) + inicio.Length;
        int j = texto.IndexOf(fin, i);
        return texto.Substring(i, j - i).Trim();
    }
    public async Task<byte[]> BuildCsvFileAsync(
        IEnumerable<string> logs,
        DateTime desde,
        DateTime hasta)
    {
        var allRows = BuildRowsFromLogs(logs.ToList());

        var rowsInRange = allRows
            .Where(r => r.Fecha >= desde && r.Fecha <= hasta)
            .ToList();

        using var ms = new MemoryStream();
        await WriteCsv(ms, desde, hasta, rowsInRange);
        return ms.ToArray();
    }
    public async Task<byte[]> BuildXlsxFileAsync(
        IEnumerable<string> logs,
        DateTime desde,
        DateTime hasta)
    {
        var allRows = BuildRowsFromLogs(logs.ToList());

        var rowsInRange = allRows
            .Where(r => r.Fecha >= desde && r.Fecha <= hasta)
            .ToList();

        using var ms = new MemoryStream();
        await WriteXlsx(ms, desde, hasta, rowsInRange);
        return ms.ToArray();
    }
}


