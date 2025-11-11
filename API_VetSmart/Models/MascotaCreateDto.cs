using System;

namespace API_VetSmart.Models
{
    public class MascotaCreateDto
    {
        public int UsuarioId { get; set; }
        public string Nombre { get; set; } = null!;
        public string? Especie { get; set; }
        public string? Raza { get; set; }
        public DateOnly? FechaNacimiento { get; set; }
        public string? FotoUrl { get; set; }
        public string? Observaciones { get; set; }
    }
}
