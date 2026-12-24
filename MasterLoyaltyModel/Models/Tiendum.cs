using System;
using System.Collections.Generic;

namespace MasterLoyaltyModel.Models;

public partial class Tiendum
{
    public int TiendaId { get; set; }

    public string Sucursal { get; set; } = null!;

    public string? Direccion { get; set; }

    public bool IsActive { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public virtual ICollection<ArticuloTiendum> ArticuloTienda { get; set; } = new List<ArticuloTiendum>();
}
