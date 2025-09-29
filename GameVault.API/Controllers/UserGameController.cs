using GameVault.Data;
using GameVault.Data.Entities;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace GameVault.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UserGamesController : ControllerBase
{
    private readonly GameVaultContext _context;

    public UserGamesController(GameVaultContext context)
    {
        _context = context;
    }

    [HttpPost]
    public IActionResult AddUserGame([FromBody] UserGame userGame)
    {
        var exists = _context.UserGames
            .Any(ug => ug.UserId == userGame.UserId && ug.GameId == userGame.GameId);

        if (exists)
        {
            return BadRequest("This user already has this game.");
        }

        _context.Users.Attach(new User { UserId = userGame.UserId });
        _context.Games.Attach(new Game { GameId = userGame.GameId });

        _context.UserGames.Add(userGame);
        _context.SaveChanges();

        return Ok(userGame);
    }



    [HttpGet]
    public IActionResult GetUserGames()
    {
        var userGames = _context.UserGames
            .Include(ug => ug.User)
            .Include(ug => ug.Game)
            .ToList();
        return Ok(userGames);
    }

}
