using DAL.Entities;
using Microsoft.EntityFrameworkCore;

public class SocialNetworkContext : DbContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<Friendship> Friendships { get; set; }
    public DbSet<Message> Messages { get; set; }

    public SocialNetworkContext(DbContextOptions<SocialNetworkContext> options)
        : base(options) { }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Let the attributes ([ForeignKey], [InverseProperty]) define the structure.
        base.OnModelCreating(modelBuilder);

        // Iterate over ALL Foreign Keys and change DeleteBehavior to Restrict in order to prevent cascade delete cycle.
        foreach (var relationship in modelBuilder.Model.GetEntityTypes().SelectMany(e => e.GetForeignKeys()))
        {
            relationship.DeleteBehavior = DeleteBehavior.Restrict;
        }
    }
}