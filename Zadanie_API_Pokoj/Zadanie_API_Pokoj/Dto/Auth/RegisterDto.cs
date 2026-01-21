using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Dto.Auth
{
    // ChatGPT
    public class RegisterDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = null!;
    }
}
