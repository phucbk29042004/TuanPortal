namespace TuanBE.Models.Entities;

public class CartItem
{
    public int Id { get; set; }
    public int CartId { get; set; }
    public int CarId { get; set; }
    public int Quantity { get; set; }
    public decimal UnitPrice { get; set; }

    public Cart Cart { get; set; } = default!;
    public Car Car { get; set; } = default!;
}

