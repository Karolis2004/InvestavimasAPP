using Investavimas.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace Investavimas.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<Company> Companies => Set<Company>();
    public DbSet<FundingRound> FundingRounds => Set<FundingRound>();
    public DbSet<Investment> Investments => Set<Investment>();
    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Company>()
            .HasMany(c => c.FundingRounds)
            .WithOne(r => r.Company)
            .HasForeignKey(r => r.CompanyId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<FundingRound>()
            .HasMany(r => r.Investments)
            .WithOne(i => i.FundingRound)
            .HasForeignKey(i => i.FundingRoundId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<User>()
            .HasMany(u => u.Investments)
            .WithOne(i => i.User)
            .HasForeignKey(i => i.UserId)
            .OnDelete(DeleteBehavior.SetNull);

        modelBuilder.Entity<User>().HasIndex(u => u.UserName).IsUnique();
        modelBuilder.Entity<User>().Property(u => u.UserName).HasMaxLength(50);
        modelBuilder.Entity<User>().Property(u => u.Role).HasMaxLength(20);

        modelBuilder.Entity<Company>().Property(c => c.Name).HasMaxLength(100);
        modelBuilder.Entity<FundingRound>().Property(r => r.Name).HasMaxLength(100);
        modelBuilder.Entity<Investment>().Property(i => i.InvestorName).HasMaxLength(100);

        var created = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        modelBuilder.Entity<Company>().HasData(
            new Company { Id = 1, Name = "GreenTech UAB", Industry = "Energetika", FoundedYear = 2020, Description = "Saulės elektrinės", CreatedAt = created },
            new Company { Id = 2, Name = "FinApp UAB", Industry = "Finansai", FoundedYear = 2022, Description = "Mobilioji bankininkystė", CreatedAt = created },
            new Company { Id = 3, Name = "MedLab UAB", Industry = "Sveikata", FoundedYear = 2019, Description = "Greitieji laboratoriniai tyrimai", CreatedAt = created });

        modelBuilder.Entity<FundingRound>().HasData(
            new FundingRound { Id = 1, CompanyId = 1, Name = "Seed", TargetAmount = 50000, Deadline = new DateTime(2026, 12, 31, 0, 0, 0, DateTimeKind.Utc), CreatedAt = created },
            new FundingRound { Id = 2, CompanyId = 1, Name = "Series A", TargetAmount = 250000, Deadline = new DateTime(2027, 6, 30, 0, 0, 0, DateTimeKind.Utc), CreatedAt = created },
            new FundingRound { Id = 3, CompanyId = 2, Name = "Seed", TargetAmount = 80000, Deadline = new DateTime(2027, 3, 1, 0, 0, 0, DateTimeKind.Utc), CreatedAt = created },
            new FundingRound { Id = 4, CompanyId = 3, Name = "Series A", TargetAmount = 500000, Deadline = new DateTime(2027, 9, 30, 0, 0, 0, DateTimeKind.Utc), CreatedAt = created });

        modelBuilder.Entity<Investment>().HasData(
            new Investment { Id = 1, FundingRoundId = 1, InvestorName = "Jonas Jonaitis", Amount = 5000, Comment = "Pirmoji investicija", InvestedAt = created },
            new Investment { Id = 2, FundingRoundId = 1, InvestorName = "Ona Onaitė", Amount = 12000, InvestedAt = created },
            new Investment { Id = 3, FundingRoundId = 3, InvestorName = "Petras Petraitis", Amount = 7500, InvestedAt = created },
            new Investment { Id = 4, FundingRoundId = 2, InvestorName = "Baltic Ventures", Amount = 100000, Comment = "Rizikos kapitalo fondas", InvestedAt = created },
            new Investment { Id = 5, FundingRoundId = 4, InvestorName = "Laura Laurinaitė", Amount = 20000, InvestedAt = created },
            new Investment { Id = 6, FundingRoundId = 4, InvestorName = "Health Angels", Amount = 150000, Comment = "Verslo angelų tinklas", InvestedAt = created });
    }
}
