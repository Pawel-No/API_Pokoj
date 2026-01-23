using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Dto
{
    public class PokojDto
    {
        public Guid Id { get; set; }
        public string Nazwa { get; set; } = string.Empty;
        public string? Opis { get; set; }
        public int LiczbaPrzedmiotow { get; set; }
        public int LiczbaDokumentow { get; set; }
    }
}
