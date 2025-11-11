using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class Mascota
{
    public int MascotaId { get; set; }

    public int UsuarioId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Especie { get; set; }

    public string? Raza { get; set; }

    public DateOnly? FechaNacimiento { get; set; }

    public string? FotoUrl { get; set; }

    public string? Observaciones { get; set; }

    public virtual ICollection<Cita> Cita { get; set; } = new List<Cita>();

    public virtual ICollection<HistorialMedico> HistorialMedicos { get; set; } = new List<HistorialMedico>();

    public virtual ICollection<MascotaAlergia> MascotaAlergia { get; set; } = new List<MascotaAlergia>();

    public virtual ICollection<MascotaVacuna> MascotaVacunas { get; set; } = new List<MascotaVacuna>();

    public virtual Usuario Usuario { get; set; } = null!;
}
