using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using WebApplication1;


    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options)
        {
        }

        public DbSet<Article> Articles { get; set; }
        public DbSet<Client> Clients { get; set; }
        public DbSet<Commande> Commandes { get; set; }
        public DbSet<LigneCommande> LignesCommande { get; set; }
    public object Client { get; internal set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration Article
            modelBuilder.Entity<Article>()
                .HasMany(a => a.LignesCommande)
                .WithOne(lc => lc.Article)
                .HasForeignKey(lc => lc.ArticleId);

            // Configuration Client
            modelBuilder.Entity<Client>()
                .HasMany(c => c.Commandes)
                .WithOne(cmd => cmd.Client)
                .HasForeignKey(cmd => cmd.ClientId);

            // Configuration Commande
            modelBuilder.Entity<Commande>()
                .HasMany(cmd => cmd.LignesCommande)
                .WithOne(lc => lc.Commande)
                .HasForeignKey(lc => lc.CommandeId);

            
        }
    }
