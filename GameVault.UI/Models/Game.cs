using System.ComponentModel.DataAnnotations;

namespace GameVault.UI.Models
{
    public class Game
    {
        public int gameId { get; set; }   

        [Required(ErrorMessage = "Game title is required.")]
        [StringLength(100, ErrorMessage = "Title cannot be longer than 100 characters.")]
        public string title { get; set; } = string.Empty;  

        [Required(ErrorMessage = "Developer is required.")]
        public string developer { get; set; } = string.Empty;   

        [Required(ErrorMessage = "Genre is required.")]
        public string genre { get; set; } = string.Empty;   

        [Required(ErrorMessage = "Platform is required.")]
        public string platform { get; set; } = string.Empty;  
    }
}