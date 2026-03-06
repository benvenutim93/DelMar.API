using System;
using System.Collections.Generic;

namespace DelMar.API.Models;

public partial class Configuracione
{
    public int IdProveedor { get; set; }

    public int ColumnaNombreLista { get; set; }

    public int ColumnaPrecioCosto { get; set; }

    public int? ColumnaCodigoExterno { get; set; }
}
