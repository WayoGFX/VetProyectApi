using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class Vacuna
{
    public int VacunaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Descripcion { get; set; }

    public virtual ICollection<MascotaVacuna> MascotaVacunas { get; set; } = new List<MascotaVacuna>();
}
