using Microsoft.EntityFrameworkCore;
using ClothingStore.Models;

namespace ClothingStore.Data
{
    public class StoreContext : DbContext
    {
        public StoreContext(DbContextOptions<StoreContext> options) : base(options) { }

        public DbSet<Polzovatel> Polzovateli { get; set; }
        public DbSet<Tovar> Tovary { get; set; }
        public DbSet<Razmer> Razmery { get; set; }
        public DbSet<RazmernyyRyad> RazmernyeRyady { get; set; }
        public DbSet<Korzina> Korzina { get; set; }
        public DbSet<Zakaz> Zakazy { get; set; }
        public DbSet<PozitsiyaZakaza> PozitsiiZakaza { get; set; }
        public DbSet<Kategoria> Kategorii { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // ✅ Составной ключ для Корзины
            modelBuilder.Entity<Korzina>()
                .HasKey(k => new { k.PolzovatelId, k.TovarId });

            // Связь RazmernyyRyad → Tovar и Razmer
            modelBuilder.Entity<RazmernyyRyad>()
                .HasOne(r => r.Tovar)
                .WithMany(t => t.Razmery)
                .HasForeignKey(r => r.TovarId);

            modelBuilder.Entity<RazmernyyRyad>()
                .HasOne(r => r.Razmer)
                .WithMany(s => s.Razmery)
                .HasForeignKey(r => r.RazmerId);

            // Связь PozitsiyaZakaza → RazmernyyRyad
            modelBuilder.Entity<PozitsiyaZakaza>()
                .HasOne(p => p.RazmernyyRyad)
                .WithMany(r => r.Pozitsii)
                .HasForeignKey(p => p.RazmernyyRyadId);

            // Связь Zakaz → Polzovatel
            modelBuilder.Entity<Zakaz>()
                .HasOne(z => z.Polzovatel)
                .WithMany(u => u.Zakazy)
                .HasForeignKey(z => z.PolzovatelId);

            // Связь PozitsiyaZakaza → Zakaz
            modelBuilder.Entity<PozitsiyaZakaza>()
                .HasOne(p => p.Zakaz)
                .WithMany(z => z.Pozitsii)
                .HasForeignKey(p => p.ZakazId);

            // Связь Tovar → Kategoria
            modelBuilder.Entity<Tovar>()
                .HasOne(t => t.Kategoria)
                .WithMany(c => c.Tovary)
                .HasForeignKey(t => t.KategoriaId);

            // Связь Korzina → Polzovatel и Tovar
            modelBuilder.Entity<Korzina>()
                .HasOne(k => k.Polzovatel)
                .WithMany(u => u.Korzina)
                .HasForeignKey(k => k.PolzovatelId);

            modelBuilder.Entity<Korzina>()
                .HasOne(k => k.Tovar)
                .WithMany()
                .HasForeignKey(k => k.TovarId);

            modelBuilder.Entity<Tovar>()
    .Property(t => t.Tsena)
    .HasPrecision(18, 2);

            modelBuilder.Entity<Zakaz>()
                .Property(z => z.Stoimost)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PozitsiyaZakaza>()
                .Property(p => p.TsenaNaMomentPokupki)
                .HasPrecision(18, 2);

        }
    }
}
