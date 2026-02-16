using LoanHubAPI.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace LoanHubAPI.Data;

public class LoanHubDbContext : DbContext
{
    public LoanHubDbContext(DbContextOptions<LoanHubDbContext> options)
        : base(options)
    { }

    public DbSet<Quote> Quotes { get; set; }
    public DbSet<Offer> Offers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<PersonalDataUser> PersonalDataUsers { get; set; }
    public DbSet<JobType> JobTypes { get; set; }
    public DbSet<LoanOffer> LoanOffers { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Offer>()
            .HasOne(o => o.Client)
            .WithMany(c => c.Offers)
            .HasForeignKey(o => o.ClientId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<Offer>()
            .HasOne(o => o.PersonalDataOffer)
            .WithMany()
            .HasForeignKey(o => o.PersonalDataUserId)
            .OnDelete(DeleteBehavior.NoAction);

        modelBuilder.Entity<User>()
            .HasOne(u => u.PersonalData)
            .WithMany()
            .HasForeignKey(u => u.PersonalDataUserId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<PersonalDataUser>()
            .HasMany(p => p.JobTypes)
            .WithMany()
            .UsingEntity(j => j.ToTable("PersonalDataUserJobTypes"));

        base.OnModelCreating(modelBuilder);
    }
}