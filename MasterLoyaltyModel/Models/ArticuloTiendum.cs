using System;
using System.Collections.Generic;

namespace MasterLoyaltyModel.Models;

public partial class ArticuloTiendum
{
    public int ArticuloTiendaId { get; set; }

    public int ArticuloId { get; set; }

    public int TiendaId { get; set; }

    public DateTime Fecha { get; set; }

    public int Stock { get; set; }

    public decimal? Precio { get; set; }

    public virtual Articulo Articulo { get; set; } = null!;

    public virtual Tiendum Tienda { get; set; } = null!;
}
