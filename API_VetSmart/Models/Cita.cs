using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class Cita
{
    public int CitaId { get; set; }

    public int MascotaId { get; set; }

    public int UsuarioId { get; set; }

    public int VeterinarioId { get; set; }

    public DateTime FechaHora { get; set; }

    public string? Motivo { get; set; }

    public string? CitaDescripcion { get; set; }

    public string? Notas { get; set; }

    public string Estado { get; set; } = null!;

    public virtual Mascota Mascota { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual Veterinario Veterinario { get; set; } = null!;
}
