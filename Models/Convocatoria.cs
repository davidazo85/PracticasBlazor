using System;
using System.Collections.Generic;

namespace Blazor.Models;

public partial class Convocatoria
{
    public int Id { get; set; }

    public int Anyo { get; set; }

    public string? Nombre { get; set; }

    public virtual ICollection<Subvencion> Subvenciones { get; set; } = new List<Subvencion>();
}
