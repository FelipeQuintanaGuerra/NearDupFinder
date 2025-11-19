using System;

namespace DTOs
{
    public class AuditExportRowDTO
    {
        public DateTime Fecha { get; set; }
        public string Usuario { get; set; }
        public string Accion { get; set; }
        public string Detalle { get; set; }
    }
}