using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using DTOs;

namespace Services;

public interface IAuditExportService
{
    Task WriteCsv(
        Stream destination,
        DateTime desde,
        DateTime hasta,
        List<AuditExportRowDTO> rows);
    
    Task WriteXlsx(
        Stream destination,
        DateTime desde,
        DateTime hasta,
        List<AuditExportRowDTO> rows);
    List<AuditExportRowDTO> BuildRowsFromLogs(List<string> logs);
    
    Task<byte[]> BuildCsvFileAsync(
        IEnumerable<string> logs,
        DateTime desde,
        DateTime hasta);

    Task<byte[]> BuildXlsxFileAsync(
        IEnumerable<string> logs,
        DateTime desde,
        DateTime hasta);


}