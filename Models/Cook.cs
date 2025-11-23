namespace BAD_MA2A_Solution_grp10.Models;

public class Cook
{
    public int CookId { get; set; }
    //public string? Cpr { get; set; }                
    public string? Navn { get; set; }
    public string? Adresse { get; set; }
    public string? Telefon { get; set; }

    // D.1 
    public bool FoodSafetyCoursePassed { get; set; }
}
