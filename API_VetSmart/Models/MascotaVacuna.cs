using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class MascotaVacuna
{
    public int MascotaVacunaId { get; set; }

    public int MascotaId { get; set; }

    public int VacunaId { get; set; }

    public DateTime FechaAplicacion { get; set; }

    public string? Lote { get; set; }

    public virtual Mascota Mascota { get; set; } = null!;

    public virtual Vacuna Vacuna { get; set; } = null!;
}
