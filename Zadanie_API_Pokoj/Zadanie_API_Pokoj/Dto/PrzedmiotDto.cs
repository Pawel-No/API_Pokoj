using System.ComponentModel.DataAnnotations;

namespace Zadanie_API_Pokoj.Dto
{
    public class PrzedmiotDto
    {
        public Guid Id { get; set; }
        public required string Nazwa { get; set; }
        public string? Kategoria { get; set; }
    }
}
