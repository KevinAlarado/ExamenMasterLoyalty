using System;
using System.Collections.Generic;

namespace MasterLoyaltyModel.Models;

public partial class ClienteArticulo
{
    public int ClienteArticuloId { get; set; }

    public int ClienteId { get; set; }

    public int ArticuloId { get; set; }

    public DateTime Fecha { get; set; }

    public int Cantidad { get; set; }

    public decimal PrecioUnitario { get; set; }

    public virtual Articulo Articulo { get; set; } = null!;

    public virtual Cliente Cliente { get; set; } = null!;

}
