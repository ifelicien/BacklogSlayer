using Microsoft.AspNetCore.Mvc;
using API.Models; // Ensure your Game.cs is in the Models folder and has this namespace

namespace API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    [HttpGet]
    public IActionResult GetGames(int page = 1, int pageSize = 5)
    {
        // 1. Define the list
        var allGames = new List<Game>
        {
            new Game { Id = 1, Title = "Path of Exile 2", Platform = "PC" },
            new Game { Id = 2, Title = "Assetto Corsa", Platform = "PC" },
            new Game { Id = 3, Title = "Elden Ring", Platform = "PC" },
            new Game { Id = 4, Title = "Cyberpunk 2077", Platform = "PC" },
            new Game { Id = 5, Title = "Forza Horizon 6", Platform = "PC" },
            new Game { Id = 6, Title = "Pokemon", Platform = "Switch" }
        };

        // 2. Apply Pagination Logic using LINQ
        // .Skip() jumps over items from previous pages
        // .Take() limits the result to the current page size
        var pagedData = allGames
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        // 3. Return an Object (not just a list) so the UI knows total counts
        return Ok(new
        {
            TotalCount = allGames.Count,
            Page = page,
            PageSize = pageSize,
            Data = pagedData
        });
    }
}