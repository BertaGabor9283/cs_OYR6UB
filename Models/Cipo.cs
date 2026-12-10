using System;
using System.Collections.Generic;

namespace cs_OYR6UB.Models;

public partial class Cipo
{
    public int CipoSk { get; set; }

    public int FutoFk { get; set; }

    public string Marka { get; set; } = null!;

    public string Modell { get; set; } = null!;

    public int MaxKm { get; set; }

    public virtual ICollection<Edze> Edzes { get; set; } = new List<Edze>();

    public virtual Futo FutoFkNavigation { get; set; } = null!;
}
