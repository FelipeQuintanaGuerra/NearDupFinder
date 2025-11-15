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
}