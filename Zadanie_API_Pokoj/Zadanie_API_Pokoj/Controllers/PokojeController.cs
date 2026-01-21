using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Zadanie_API_Pokoj.Data;
using Zadanie_API_Pokoj.Dto;
using Zadanie_API_Pokoj.Models;

namespace Zadanie_API_Pokoj.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PokojeController : ControllerBase
    {
        private readonly AppDbContext _context;
        public PokojeController(AppDbContext context)
        {
            _context = context;
        }

        [Authorize]
        [HttpGet]
        public IActionResult Get()
        {
            var pokoje = _context.Pokoje;
            var pokojeDto = pokoje.Select(pokoj => new PokojDto
            {
                Id = pokoj.Id,
                Nazwa = pokoj.Nazwa,
                Opis = pokoj.Opis
            });
            return Ok(pokojeDto);
        }

        [Authorize]
        [HttpGet("{id}")]
        public IActionResult Get(Guid id)
        {
            var pokoj = _context.Pokoje.SingleOrDefault(x => x.Id == id);
            if(pokoj == null)
            {
                return NotFound();
            }
            var pokojDto = new PokojDto
            {
                Id = pokoj.Id,
                Nazwa = pokoj.Nazwa,
                Opis = pokoj.Opis
            };
            return Ok(pokojDto);
        }

        [Authorize]
        [HttpGet("search")]
        public IActionResult Search([FromQuery] string? query)
        {
            if(string.IsNullOrWhiteSpace(query))
            {
                return Get();
            }
            var pokoje = _context.Pokoje.Where(pokoj => pokoj.Nazwa.Contains(query) || (pokoj.Opis != null && pokoj.Opis.Contains(query)));
            var pokojeDto = pokoje.Select(pokoj => new PokojDto
            {
                Id = pokoj.Id,
                Nazwa = pokoj.Nazwa,
                Opis = pokoj.Opis
            });
            return Ok(pokojeDto);

        }

        [Authorize]
        [HttpPost]
        public IActionResult Post(CreatePokojDto przeslanyPokoj)
        {
            var pokoj = new Pokoj
            {
                Nazwa = przeslanyPokoj.Nazwa,
                Opis = przeslanyPokoj.Opis
            };
            _context.Pokoje.Add(pokoj);
            _context.SaveChanges();
            var pokojDto = new PokojDto
            {
                Id = pokoj.Id,
                Nazwa = pokoj.Nazwa,
                Opis = pokoj.Opis
            };
            return Created($"api/pokoje/{pokojDto.Id}", pokojDto);
        }

        [Authorize]
        [HttpPut("{id}")]
        public IActionResult Put(Guid id, [FromBody] UpdatePokojDto przeslanyPokoj)
        {
            var istniejacyPokoj = _context.Pokoje.SingleOrDefault(x => x.Id == id);
            if (istniejacyPokoj == null)
            {
                return NotFound();
            }

            istniejacyPokoj.Nazwa = przeslanyPokoj.Nazwa;
            istniejacyPokoj.Opis = przeslanyPokoj.Opis;

            _context.Pokoje.Update(istniejacyPokoj);
            _context.SaveChanges();
            return NoContent();
        }

        [Authorize]
        [HttpDelete("{id}")]
        public IActionResult Delete(Guid id)
        {
            var pokoj = _context.Pokoje.SingleOrDefault(x => x.Id == id);
            if (pokoj == null)
            {
                return NotFound();
            }

            _context.Pokoje.Remove(pokoj);
            _context.SaveChanges();
            return NoContent();
        }
    }
}
