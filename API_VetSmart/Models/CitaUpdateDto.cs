using System;

namespace API_VetSmart.Models
{
    public class CitaUpdateDto
    {
        public DateTime FechaHora { get; set; }
        public string? Motivo { get; set; }
        public string? CitaDescripcion { get; set; }
        public string? Notas { get; set; }
        public string Estado { get; set; } = null!;
    }
}
