using System;
using System.IO;
using System.Threading.Tasks;

namespace Services
{
    public interface IAuditExportService
    {
        Task WriteCsv(Stream destination, DateTime desde, DateTime hasta, string? separador);
        Task WriteXlsx(Stream destination, DateTime desde, DateTime hasta);
    }
}