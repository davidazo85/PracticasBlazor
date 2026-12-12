using System;
using System.Collections.Generic;

namespace Blazor.Models;

public partial class Revision
{
    public int Id { get; set; }

    public int IdTecnico { get; set; }

    public int IdSubvencion { get; set; }

    public DateOnly? FechaAsignacion { get; set; }

    public virtual Subvencion IdSubvencionNavigation { get; set; } = null!;

    public virtual Tecnico IdTecnicoNavigation { get; set; } = null!;
}
