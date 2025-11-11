using System;
using System.Collections.Generic;

namespace API_VetSmart.Models;

public partial class MascotaAlergia
{
    public int MascotaAlergiaId { get; set; }

    public int MascotaId { get; set; }

    public int AlergiaId { get; set; }

    public string? Notas { get; set; }

    public virtual Alergia Alergia { get; set; } = null!;

    public virtual Mascota Mascota { get; set; } = null!;
}
