using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Dto
{
    public class UpdatePokojDto
    {
        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Nazwa { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Opis { get; set; }
    }
}
