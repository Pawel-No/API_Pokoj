using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Dto
{
    public class DokumentDto
    {
        public Guid Id { get; set; }
        public required string Nazwa { get; set; }
        public string? TypPliku { get; set; }

        public Guid? PrzedmiotId { get; set; }
    }
}
