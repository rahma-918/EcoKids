using EcoKids.Models;
using Microsoft.EntityFrameworkCore;

namespace EcoKids.Data;

public class EcoKidsContext : DbContext
{
    public EcoKidsContext(DbContextOptions<EcoKidsContext> options) : base(options) { }

    public DbSet<Joueur> Joueurs => Set<Joueur>();
    public DbSet<ProgressionMission> Progressions => Set<ProgressionMission>();
    public DbSet<TotalEvenement> Totaux => Set<TotalEvenement>();

    // --- LA NOUVELLE TABLE EST ICI ---
    public DbSet<Activite> Activites => Set<Activite>();

    protected override void OnModelCreating(ModelBuilder b)
    {
        b.Entity<ProgressionMission>(e =>
        {
            e.HasKey(p => new { p.JoueurId, p.MissionId });
            e.HasOne<Joueur>().WithMany().HasForeignKey(p => p.JoueurId).OnDelete(DeleteBehavior.Cascade);
        });

        b.Entity<TotalEvenement>(e =>
        {
            e.HasKey(t => new { t.JoueurId, t.Type });
            e.HasOne<Joueur>().WithMany().HasForeignKey(t => t.JoueurId).OnDelete(DeleteBehavior.Cascade);
        });

        // --- CONFIGURATION DE LA RELATION POUR L'ACTIVITE ---
        b.Entity<Activite>(e =>
        {
            e.HasOne<Joueur>().WithMany().HasForeignKey(a => a.JoueurId).OnDelete(DeleteBehavior.Cascade);
        });
    }
}