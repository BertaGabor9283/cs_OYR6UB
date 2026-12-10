using System;
using System.Collections.Generic;

namespace cs_OYR6UB.Models;

public partial class Edze
{
    public int EdzesSk { get; set; }

    public int FutoFk { get; set; }

    public int? CipoFk { get; set; }

    public DateOnly Datum { get; set; }

    public double TavolsagKm { get; set; }

    public int IdotartamMp { get; set; }

    public int? AtlagPulzus { get; set; }

    public string? Megjegyzes { get; set; }

    public virtual Cipo? CipoFkNavigation { get; set; }

    public virtual Futo FutoFkNavigation { get; set; } = null!;
}
