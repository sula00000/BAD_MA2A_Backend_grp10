namespace BAD_MA2A_Solution_grp10.Models;


public class OrderDish
{
    public int OrderDishId { get; set; }

    public int Antal { get; set; }

    public Order Order { get; set; }
    public int OrderId { get; set; }   // ← dette er fremmednøglen


    public Dish Dish { get; set; }
    public int DishId { get; set; }   // ← dette er fremmednøglen


}