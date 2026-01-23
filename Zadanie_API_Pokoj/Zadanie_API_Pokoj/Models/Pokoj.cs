using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Models
{
    public class Pokoj
    {
        public Guid Id { get; set; }
        [Required]
        [StringLength(200)]
        public string Nazwa { get; set; } = string.Empty;
        [StringLength(1000)]
        public string? Opis { get; set; }

        public ICollection<Przedmiot> Przedmioty { get; set; } = new List<Przedmiot>();
        public ICollection<Dokument> Dokumenty { get; set; } = new List<Dokument>();
    }
}
