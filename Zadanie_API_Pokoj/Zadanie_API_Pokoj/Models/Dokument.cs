using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Models
{
    public class Dokument
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(200)]
        public required string Nazwa { get; set; }
        [StringLength(50)]
        public string? TypPliku { get; set; }

        public Guid? PrzedmiotId { get; set; }
        public Przedmiot? Przedmiot { get; set; }

        public Guid? PokojId { get; set; }
        public Pokoj? Pokoj { get; set; }
    }
}
