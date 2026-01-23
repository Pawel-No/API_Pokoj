using Zadanie_API_Pokoj.Models;

namespace Zadanie_API_Pokoj.Dto
{
    public class PokojZawartoscDto : PokojDto
    {
        public required ICollection<PrzedmiotDto> Przedmioty { get; set; }
        public required ICollection<DokumentDto> Dokumenty { get; set; }
    }
}
