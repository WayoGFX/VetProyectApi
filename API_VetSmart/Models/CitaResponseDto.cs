using System;

namespace API_VetSmart.Models
{
    public class CitaResponseDto
    {
        public int CitaId { get; set; }
        public int MascotaId { get; set; }
        public string MascotaNombre { get; set; } = null!;
        public string? MascotaFotoUrl { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = null!;
        public int VeterinarioId { get; set; }
        public string VeterinarioNombre { get; set; } = null!;
        public DateTime FechaHora { get; set; }
        public string? Motivo { get; set; }
        public string? CitaDescripcion { get; set; }
        public string? Notas { get; set; }
        public string Estado { get; set; } = null!;
    }
}
