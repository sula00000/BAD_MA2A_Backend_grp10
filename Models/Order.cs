namespace BAD_MA2A_Solution_grp10.Models;


public class Order
{
    public int OrderId { get; set; }

    public DateTime Tidspunkt { get; set; }

    public string? Total { get; set; }

    public Customer Customer { get; set; }
    public int CustomerId { get; set; }   // ← dette er fremmednøglen


}