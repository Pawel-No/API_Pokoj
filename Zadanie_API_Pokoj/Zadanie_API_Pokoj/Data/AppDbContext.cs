using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System.Reflection.Metadata;
using Zadanie_API_Pokoj.Models;

namespace Zadanie_API_Pokoj.Data
{
    public class AppDbContext : IdentityDbContext
    {
        public AppDbContext(DbContextOptions options) : base(options)
        {
        }

        public DbSet<Pokoj> Pokoje { get; set; }
        public DbSet<Przedmiot> Przedmioty { get; set; }
        public DbSet<Dokument> Dokumenty { get; set; }

        // ChatGPT tak aby działały połączenia bez problemu i dało się wykonać Migrację
        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Przedmiot>()
                .HasOne(b => b.Pokoj)
                .WithMany(r => r.Przedmioty)
                .HasForeignKey(b => b.PokojId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Entity<Dokument>()
                .HasOne(d => d.Pokoj)
                .WithMany(r => r.Dokumenty)
                .HasForeignKey(d => d.PokojId)
                .OnDelete(DeleteBehavior.Restrict);

            builder.Entity<Dokument>()
                .HasOne(d => d.Przedmiot)
                .WithMany(b => b.Dokumenty)
                .HasForeignKey(d => d.PrzedmiotId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
