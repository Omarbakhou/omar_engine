using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using omar_engine.Models;

namespace omar_engine.Models
{
    public class AppDbContext : IdentityDbContext<ApplicationUser>
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<Studio> Studios { get; set; }
        public DbSet<Jeu> Jeux { get; set; }
        public DbSet<Joueurs> Joueurs { get; set; }
        public DbSet<JoueurJeu> JoueurJeux { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure many-to-many relationship between Joueurs and Jeux
            modelBuilder.Entity<JoueurJeu>()
                .HasKey(jj => jj.Id);

            modelBuilder.Entity<JoueurJeu>()
                .HasOne(jj => jj.Joueur)
                .WithMany(j => j.JoueurJeux)
                .HasForeignKey(jj => jj.JoueurId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<JoueurJeu>()
                .HasOne(jj => jj.Jeu)
                .WithMany(j => j.JoueurJeux)
                .HasForeignKey(jj => jj.JeuId)
                .OnDelete(DeleteBehavior.Cascade);

            // Ensure unique combination of JoueurId and JeuId
            modelBuilder.Entity<JoueurJeu>()
                .HasIndex(jj => new { jj.JoueurId, jj.JeuId })
                .IsUnique();
        }
    }
}