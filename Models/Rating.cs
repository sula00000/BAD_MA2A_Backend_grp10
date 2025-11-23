namespace BAD_MA2A_Solution_grp10.Models;


public class Rating
{
    public int RatingId { get; set; }

    public decimal Stjerner { get; set; }

    public string? Kommentar { get; set; }

    public Cook Cook { get; set; }
    public int CookId { get; set; }   // ← dette er fremmednøglen


    public Customer Customer { get; set; }
    public int CustomerId { get; set; }   // ← dette er fremmednøglen


}