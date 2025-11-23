namespace BAD_MA2A_Solution_grp10.Models;


public class Rute
{
    public int RuteId { get; set; }

    public string? Adresse { get; set; }

    public DateTime Tidspunkt { get; set; }

    public string? Type { get; set; }

    public Trip Trip { get; set; }
    public int TripId { get; set; }   // ← dette er fremmednøglen


}