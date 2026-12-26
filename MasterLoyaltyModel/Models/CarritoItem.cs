
namespace MasterLoyaltyModel.Models;

public class CarritoItem
{
    public int CarritoItemId { get; set; }
    public int ClienteId { get; set; }
    public int ArticuloId { get; set; }
    public int Cantidad { get; set; } = 1;
    public decimal PrecioUnitario { get; set; }
    public DateTime FechaAgregado { get; set; } = DateTime.UtcNow;

    public Cliente Cliente { get; set; } = default!;
    public Articulo Articulo { get; set; } = default!;
}