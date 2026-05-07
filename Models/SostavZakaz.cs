using System;
using System.Collections.Generic;

namespace P.Models;

public partial class SostavZakaz
{
    public int IdTovar { get; set; }

    public int IdZakaz { get; set; }

    public int KolZakaz { get; set; }

    public virtual Tovar IdTovarNavigation { get; set; } = null!;
}
