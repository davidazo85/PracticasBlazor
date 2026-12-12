using System;
using System.Collections.Generic;

namespace Blazor.Models;

public partial class EntidadLocal
{
    public int Id { get; set; }

    public string Cif { get; set; } = null!;

    public string Nombre { get; set; } = null!;

    public string CodigoIne { get; set; } = null!;

    public virtual ICollection<Subvencion> Subvenciones { get; set; } = new List<Subvencion>();
}
