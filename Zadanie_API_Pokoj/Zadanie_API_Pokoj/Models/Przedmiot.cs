using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Models
{
    public class Przedmiot
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(200)]
        public required string Nazwa { get; set; }
        [StringLength(1000)]
        public string? Kategoria { get; set; }

        [Required]
        public Guid PokojId { get; set; }
        public required Pokoj Pokoj { get; set; }

        public ICollection<Dokument> Dokumenty { get; set; } = new List<Dokument>();
    }
}
