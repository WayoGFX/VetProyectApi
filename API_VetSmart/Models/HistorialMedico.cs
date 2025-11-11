using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class HistorialMedico
{
    public int HistorialId { get; set; }

    public int MascotaId { get; set; }

    public int VeterinarioId { get; set; }

    public int UsuarioId { get; set; }

    public string? Diagnostico { get; set; }

    public string? Tratamiento { get; set; }

    public string? NotasAdicionales { get; set; }

    public DateTime FechaConsulta { get; set; }

    public virtual Mascota Mascota { get; set; } = null!;

    public virtual Usuario Usuario { get; set; } = null!;

    public virtual Veterinario Veterinario { get; set; } = null!;
}
