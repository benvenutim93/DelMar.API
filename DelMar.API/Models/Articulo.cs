using System;
using System.Collections.Generic;

namespace DelMar.API.Models;

public partial class Articulo
{
    public int Id { get; set; }

    public int IdCategoria { get; set; }

    public int IdProveedor { get; set; }

    public string Nombre { get; set; } = null!;

    public string NombreLista { get; set; } = null!;

    public int Contenido { get; set; }

    public string Unidad { get; set; } = null!;

    public decimal PrecioCosto { get; set; }

    public decimal Porcentaje { get; set; }

    public DateTime? FechaActualizacion { get; set; }

    public decimal? PrecioVenta { get; set; }

    public int? CodigoExterno { get; set; }

    public virtual Categoria IdCategoriaNavigation { get; set; } = null!;

    public virtual Proveedore IdProveedorNavigation { get; set; } = null!;
}
