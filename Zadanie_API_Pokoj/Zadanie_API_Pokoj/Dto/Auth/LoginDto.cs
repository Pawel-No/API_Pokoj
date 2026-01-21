using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Dto.Auth
{
    // ChatGPT
    public class LoginDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; } = null!;

        [Required]
        public string Password { get; set; } = null!;
    }
}
