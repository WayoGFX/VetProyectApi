namespace API_VetSmart.Models
{
    public class CitaCreateDto
    {
        public int MascotaId { get; set; }
        public int UsuarioId { get; set; }
        public int VeterinarioId { get; set; }
        public DateTime FechaHora { get; set; }
        public string? Motivo { get; set; }
        public string? CitaDescripcion { get; set; }
        public string? Notas { get; set; }
        public string Estado { get; set; } = null!;
    }
}
