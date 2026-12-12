using System;
using System.Collections.Generic;

namespace Blazor.Models;

public partial class Tecnico
{
    public int Id { get; set; }

    public string Nombre { get; set; } = null!;

    public string Email { get; set; } = null!;

    public virtual ICollection<Revision> Revisions { get; set; } = new List<Revision>();
}
