using System;

namespace API_VetSmart.Models
{
    public class MascotaResponseDto
    {
        public int MascotaId { get; set; }
        public int UsuarioId { get; set; }
        public string UsuarioNombre { get; set; } = null!;
        public string Nombre { get; set; } = null!;
        public string? Especie { get; set; }
        public string? Raza { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
    }
}
