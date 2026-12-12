using System;
using System.Collections.Generic;

namespace Blazor.Models;

public partial class Subvencion
{
    public int Idsubvencion { get; set; }

    public string NumeroExpediente { get; set; } = null!;

    public decimal ImporteSolicitado { get; set; }

    public string Estado { get; set; } = null!;

    public int IdEntidad { get; set; }

    public int IdConvocatoria { get; set; }

    public virtual Convocatoria IdConvocatoriaNavigation { get; set; } = null!;

    public virtual EntidadLocal IdEntidadNavigation { get; set; } = null!;

    public virtual ICollection<Revision> Revisions { get; set; } = new List<Revision>();
}
