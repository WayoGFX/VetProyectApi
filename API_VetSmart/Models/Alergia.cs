using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class Alergia
{
    public int AlergiaId { get; set; }

    public string Nombre { get; set; } = null!;

    public string? Tipo { get; set; }

    public virtual ICollection<MascotaAlergia> MascotaAlergia { get; set; } = new List<MascotaAlergia>();
}
