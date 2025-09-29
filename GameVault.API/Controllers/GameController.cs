using Microsoft.AspNetCore.Mvc;
using GameVault.Data;
using GameVault.Data.Entities;
using System.Linq;

namespace GameVault.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GamesController : ControllerBase
{
    private readonly GameVaultContext _context;

    public GamesController(GameVaultContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult CreateGame([FromBody] Game game)
    {
        _context.Games.Add(game);
        _context.SaveChanges();
        return Ok(game);
    }

    [HttpGet]
    public IActionResult GetGames()
    {
        var games = _context.Games.ToList();
        return Ok(games);
    }

    [HttpPut("{id}")]
    public IActionResult UpdateGame(int id, [FromBody] Game updatedGame)
    {
        var existingGame = _context.Games.Find(id);
        if (existingGame == null)
        {
            return NotFound();
        }

        existingGame.Title = updatedGame.Title;
        existingGame.Genre = updatedGame.Genre;
        

        _context.SaveChanges();
        return Ok(existingGame);
    }

    [HttpDelete("{id}")]
    public IActionResult DeleteGame(int id)
    {
        var game = _context.Games.Find(id);
        if (game == null)
        {
            return NotFound();
        }

        _context.Games.Remove(game);
        _context.SaveChanges();
        return Ok();
    }
}
