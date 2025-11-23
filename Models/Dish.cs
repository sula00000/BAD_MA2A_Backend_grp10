namespace BAD_MA2A_Solution_grp10.Models;

public class Dish
{
    public int DishId { get; set; }
    public string? Navn { get; set; }

    [NonNegativePrice]
    public string? Pris { get; set; }
    public int Antal { get; set; }

    public DateTime Start { get; set; }   // ændret
    public DateTime Slut { get; set; }    // ændret
    public Cook cook { get; set; }
}
