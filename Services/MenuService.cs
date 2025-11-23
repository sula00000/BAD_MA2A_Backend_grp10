using BAD_MA2A_Solution_grp10.Data;
using BAD_MA2A_Solution_grp10.Models;
using Microsoft.EntityFrameworkCore;

namespace BAD_MA2A_Solution_grp10.Services;

public class MenuService
{
    private readonly FoodAppContext con;

    public MenuService(FoodAppContext context)
    {
        con = context;
    }

    public List<Dish> getAll()
    {
        return con.dishes.ToList();
    }

    public Dish? Get(int id) => con.dishes.FirstOrDefault(d => d.DishId == id);

    public void Add(Dish dish)
    {
        con.dishes.Add(dish);
        con.SaveChanges();
    }

    public void Delete(int id)
    {
        var dish = Get(id);
        if (dish is null)
            return;

        con.dishes.Remove(dish);
        con.SaveChanges();
    }

    public void Update(Dish dish)
    {
        var existingDish = con.dishes.FirstOrDefault(d => d.DishId == dish.DishId);
        if (existingDish == null)
            return;

        existingDish.Navn = dish.Navn;
        existingDish.Pris = dish.Pris;
        existingDish.Antal = dish.Antal;
        existingDish.Start = dish.Start;
        existingDish.Slut = dish.Slut;
        // existingDish.cook.CookId = dish.cook?.CookId ?? existingDish.cook?.CookId ?? 0;

        con.SaveChanges();
    }

    public List<Cook> getAllCooks()
    {
        return con.Cooks.ToList();
    }

    public object? GetOrderDish(int id)
    {
        var result = con.OrderDishes
            .Include(od => od.Dish)
            .ThenInclude(d => d.cook)
            .Where(od => od.OrderId == id)         // <-- dette er nyt
            .Select(od => new
            {
                Navn = od.Dish.Navn,      // retten
                Antal = od.Antal,         // antal fra OrderDish
                Cook = od.Dish.cook.Navn  // kokkens navn
            })
            .FirstOrDefault();

        return result;
    }

    public object? GetRute(int id)
    {
        var result = con.Ruter
            .Where(tr => tr.TripId == id)
            .Select(r => new
            {
                Adresse = r.Adresse,
                tidspunkt = r.Tidspunkt,
                type = r.Type
            })
            .FirstOrDefault();

        return result;
    }

    public object? GetRating(int id)
    {
        var result = con.Ratings
            .Where(r => r.CookId == id)
            .Include(r => r.Cook)
            .GroupBy(r => r.Cook.Navn)
            .Select(g => new
            {
                Cook = g.Key,
                Avg_Rating = g.Average(r => r.Stjerner)
            })
            .FirstOrDefault();

        return result;
    }

    public IEnumerable<object> GetCyclist(int id)
    {
        var result = con.Trips
            .Where(t => t.CyclistId == id)
            .GroupBy(t => t.Start.Month)
            .AsEnumerable()
            .Select(g => new
            {
                Måned = new DateTime(1, g.Key, 1).ToString(
                    "MMMM",
                    new System.Globalization.CultureInfo("da-DK")),
                Minutter = Math.Round(
                    g.Sum(t => (t.Slut - t.Start).TotalSeconds) / 60.0, 2),
                Total_Indtjening = g.Sum(t => t.Løn)
            })
            .OrderBy(x => x.Måned)
            .ToList();

        return result;
    }

    public IEnumerable<object> GetOrderDetails(int id)
    {
        var result = con.OrderDishes
            .Include(od => od.Order)
            .Include(od => od.Dish)
            .Where(od => od.OrderId == id)
            .Select(od => new
            {
                OrderId = od.Order.OrderId,
                Tidspunkt = od.Order.Tidspunkt,
                Dish = od.Dish.Navn,
                Antal = od.Antal,
                Total = od.Order.Total
            })
            .ToList();

        return result;
    }
}
