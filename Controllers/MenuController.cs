using BAD_MA2A_Solution_grp10.Models;
using BAD_MA2A_Solution_grp10.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BAD_MA2A_Solution_grp10.Controllers
{
  [ApiController]
  [Route("[controller]")]
  [Authorize]   // alt kræver login, medmindre AllowAnonymous
  public class MenuController : ControllerBase
  {
    private readonly MenuService serve;

    public MenuController(MenuService service)
    {
      serve = service;
    }

    // QUERY 2 – må være anonym
    [AllowAnonymous]
    [HttpGet]
    public ActionResult<List<Dish>> GetAll() =>
        serve.getAll();

    // CRUD
    [HttpPut("{id}")]
    public IActionResult Update(int id, Dish dish)
    {
      if (id != dish.DishId)
        return BadRequest();

      var existing = serve.Get(id);
      if (existing == null)
        return NotFound();

      serve.Update(dish);
      return NoContent();
    }

    [HttpPost]
    public IActionResult Create(Dish dish)
    {
      serve.Add(dish);
      return CreatedAtAction(nameof(GetAll), new { id = dish.DishId }, dish);
    }

    [HttpPatch("{id}")]
    public IActionResult Patch(int id, Dish updatedDish)
    {
      var existing = serve.Get(id);
      if (existing == null) return NotFound();

      if (!string.IsNullOrEmpty(updatedDish.Navn))
        existing.Navn = updatedDish.Navn;
      if (!string.IsNullOrEmpty(updatedDish.Pris))
        existing.Pris = updatedDish.Pris;
      if (updatedDish.Antal != 0)
        existing.Antal = updatedDish.Antal;
      if (updatedDish.Start != default)
        existing.Start = updatedDish.Start;
      if (updatedDish.Slut != default)
        existing.Slut = updatedDish.Slut;

      serve.Update(existing);
      return NoContent();
    }

    [HttpDelete("{id}")]
    public IActionResult Delete(int id)
    {
      var dish = serve.Get(id);
      if (dish == null) return NotFound();

      serve.Delete(id);
      return NoContent();
    }

    // QUERY 1 – Manager/Admin
    [Authorize(Roles = "Manager,Admin")]
    [HttpGet("Cooks")]
    public ActionResult<List<Cook>> GetAllCooks() => serve.getAllCooks();

    // QUERY 3 – kræver login
    [HttpGet("OrderDish/{id}")]
    public IActionResult GetOrderDish(int id) => Ok(serve.GetOrderDish(id));

    // QUERY 4 – Cyclist/Admin
    [Authorize(Roles = "Cyclist,Admin")]
    [HttpGet("Rute/{id}")]
    public IActionResult GetRute(int id) => Ok(serve.GetRute(id));

    // QUERY 5 – Cook/Admin
    [Authorize(Roles = "Cook,Admin")]
    [HttpGet("Rating/{id}")]
    public IActionResult GetRating(int id) => Ok(serve.GetRating(id));

    // QUERY 6 – Cyclist/Admin
    [Authorize(Roles = "Cyclist,Admin")]
    [HttpGet("CyclistStats/{id}")]
    public IActionResult GetCyclistStats(int id)
    {
      var result = serve.GetCyclist(id);
      if (!result.Any()) return NotFound();
      return Ok(result);
    }

    // Ekstra query
    [HttpGet("OrderDetails/{id}")]
    public IActionResult GetOrderDetails(int id)
    {
      var result = serve.GetOrderDetails(id);
      if (!result.Any()) return NotFound();
      return Ok(result);
    }
  }
}
