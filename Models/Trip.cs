namespace BAD_MA2A_Solution_grp10.Models;


public class Trip
{
    public int TripId { get; set; }

    public DateTime Start { get; set; }

    public DateTime Slut { get; set; }

    public int Løn { get; set; }

    public Cyclist Cyclist { get; set; }
    public int CyclistId { get; set; }   // ← dette er fremmednøglen


}