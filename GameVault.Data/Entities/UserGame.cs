using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GameVault.Data.Entities;

public class UserGame
{
    public int UserId { get; set; }
    public int GameId { get; set; }
    public string Status { get; set; } = "Backlog"; // Completed, In Progress, Backlog

    // Navigation properties
    public User? User { get; set; }
    public Game? Game { get; set; }
}