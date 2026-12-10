using System;
using System.Collections.Generic;

namespace cs_OYR6UB.Models;

public partial class Futo
{
    public int FutoSk { get; set; }

    public string Nev { get; set; } = null!;

    public string Email { get; set; } = null!;

    public int SzuletesiEv { get; set; }

    public int MaxPulzus { get; set; }

    public string Varos { get; set; } = null!;

    public virtual ICollection<Cipo> Cipos { get; set; } = new List<Cipo>();

    public virtual ICollection<Edze> Edzes { get; set; } = new List<Edze>();
}
