using Microsoft.EntityFrameworkCore;
using Festivalcompanion.Models;

namespace FestivalCompanion.Data;

public class FestivalCompanionContext(
    DbContextOptions<FestivalCompanionContext> options
) : DbContext(options)
{
    public DbSet<User> Users { get; set; }
    public DbSet<Festival> Festivals { get; set; }
    public DbSet<Transaction> Transactions { get; set; }

    public DbSet<Quest> Quests { get; set; } = default!;
    public DbSet<FestivalUser> FestivalUsers { get; set; }
    
    public DbSet<Wristband> Wristbands { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().ToTable("users");
        modelBuilder.Entity<Festival>().ToTable("festivals");
        modelBuilder.Entity<Transaction>().ToTable("transactions");
        modelBuilder.Entity<FestivalUser>().ToTable("festival_user");
        modelBuilder.Entity<Wristband>().ToTable("wristbands");
        modelBuilder.Entity<Wallet>().ToTable("wallet");
        
        modelBuilder.Entity<User>(entity =>
    {
        entity.ToTable("users");

        entity.Property(u => u.Id).HasColumnName("id");
        entity.Property(u => u.Name).HasColumnName("name");
        entity.Property(u => u.Email).HasColumnName("email");
        entity.Property(u => u.Password).HasColumnName("password");
        entity.Property(u => u.Verified).HasColumnName("verified");

        entity.HasIndex(u => u.Email).IsUnique();
        entity.HasMany(u => u.FestivalUsers)
            .WithOne()
            .HasForeignKey(fu => fu.UserId);
    });

    // Festivals
    modelBuilder.Entity<Festival>(entity =>
    {
        entity.ToTable("festival");

        entity.Property(f => f.Id).HasColumnName("id");
        entity.Property(f => f.Name).HasColumnName("name");
        entity.Property(f => f.Location).HasColumnName("location");
        entity.Property(f => f.StartDate).HasColumnName("start_date");
        entity.Property(f => f.EndDate).HasColumnName("end_date");
        entity.Property(f => f.FestivalImage).HasColumnName("image");
    });

    // Festival Users
    modelBuilder.Entity<FestivalUser>(entity =>
    {
        entity.ToTable("festival_user");

        entity.Property(fu => fu.Id).HasColumnName("id");
        entity.Property(fu => fu.UserId).HasColumnName("user_id");
        entity.Property(fu => fu.FestivalId).HasColumnName("festival_id");

        entity.HasIndex(fu => new { fu.FestivalId, fu.UserId })
            .IsUnique();
    });

    // Wristbands
    modelBuilder.Entity<Wristband>(entity =>
    {
        entity.ToTable("wristband");

        entity.Property(w => w.Id).HasColumnName("id");
        entity.Property(w => w.NfcUid).HasColumnName("nfc_uid");
        entity.Property(w => w.UserId).HasColumnName("user_id");
        entity.Property(w => w.Status).HasColumnName("status");
    });

    // Transactions
    modelBuilder.Entity<Transaction>(entity =>
    {
        entity.ToTable("transactions");

        entity.Property(t => t.Id).HasColumnName("id");
        entity.Property(t => t.WalletId).HasColumnName("wallet_id");
        entity.Property(t => t.Amount).HasColumnName("amount");
        entity.Property(t => t.Status).HasColumnName("status");
    });

    // Wallet
    modelBuilder.Entity<Wallet>(entity =>
    {
        entity.ToTable("wallet");

        entity.Property(w => w.Id).HasColumnName("id");
        entity.Property(w => w.FestivalUserId).HasColumnName("festival_user_id");
        entity.Property(w => w.Balance).HasColumnName("balance");
    });

// User
        modelBuilder.Entity<User>()
            .HasIndex(u => u.Email)
            .IsUnique();
        
        modelBuilder.Entity<FestivalUser>()
            .HasIndex(fu => new { fu.FestivalId, fu.UserId })
            .IsUnique();
        modelBuilder.Entity<FestivalUser>()
            .ToTable("FestivalUsers");

        modelBuilder.Entity<FestivalUser>()
            .HasIndex(fu => new { fu.FestivalId, fu.UserId })
            .IsUnique();
        
        modelBuilder.Entity<Festival>().HasData(
    new Festival
    {
        Id = 1,
        Name = "Paaspop",
        Location = "Schijndel",
        StartDate = new DateOnly(2027, 3, 26),
        EndDate = new DateOnly(2027, 3, 28),
        FestivalImage = "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 2,
        Name = "DGTL",
        Location = "Amsterdam",
        StartDate = new DateOnly(2027, 3, 26),
        EndDate = new DateOnly(2027, 3, 28),
        FestivalImage = "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 3,
        Name = "Best Kept Secret",
        Location = "Hilvarenbeek",
        StartDate = new DateOnly(2027, 6, 11),
        EndDate = new DateOnly(2027, 6, 13),
        FestivalImage = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 4,
        Name = "Pinkpop",
        Location = "Landgraaf",
        StartDate = new DateOnly(2027, 6, 18),
        EndDate = new DateOnly(2027, 6, 20),
        FestivalImage = "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 5,
        Name = "Defqon.1",
        Location = "Biddinghuizen",
        StartDate = new DateOnly(2027, 6, 24),
        EndDate = new DateOnly(2027, 6, 27),
        FestivalImage = "https://images.unsplash.com/photo-1507874457470-272b3c8d8ee2?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 6,
        Name = "Concert at SEA",
        Location = "Brouwersdam",
        StartDate = new DateOnly(2027, 6, 24),
        EndDate = new DateOnly(2027, 6, 26),
        FestivalImage = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 7,
        Name = "Down The Rabbit Hole",
        Location = "Beuningen",
        StartDate = new DateOnly(2027, 7, 2),
        EndDate = new DateOnly(2027, 7, 4),
        FestivalImage = "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 8,
        Name = "Awakenings Festival",
        Location = "Hilvarenbeek",
        StartDate = new DateOnly(2027, 7, 9),
        EndDate = new DateOnly(2027, 7, 11),
        FestivalImage = "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 9,
        Name = "North Sea Jazz",
        Location = "Rotterdam",
        StartDate = new DateOnly(2027, 7, 9),
        EndDate = new DateOnly(2027, 7, 11),
        FestivalImage = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 10,
        Name = "Zwarte Cross",
        Location = "Lichtenvoorde",
        StartDate = new DateOnly(2027, 7, 15),
        EndDate = new DateOnly(2027, 7, 18),
        FestivalImage = "https://images.unsplash.com/photo-1459749411175-04bf5292ceea?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 11,
        Name = "Dekmantel",
        Location = "Amsterdam",
        StartDate = new DateOnly(2027, 7, 28),
        EndDate = new DateOnly(2027, 8, 1),
        FestivalImage = "https://images.unsplash.com/photo-1507874457470-272b3c8d8ee2?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 12,
        Name = "Solar Weekend",
        Location = "Roermond",
        StartDate = new DateOnly(2027, 7, 29),
        EndDate = new DateOnly(2027, 8, 1),
        FestivalImage = "https://images.unsplash.com/photo-1492684223066-81342ee5ff30?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 13,
        Name = "Lowlands",
        Location = "Biddinghuizen",
        StartDate = new DateOnly(2027, 8, 20),
        EndDate = new DateOnly(2027, 8, 22),
        FestivalImage = "https://images.unsplash.com/photo-1506157786151-b8491531f063?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 14,
        Name = "Mysteryland",
        Location = "Haarlemmermeer",
        StartDate = new DateOnly(2027, 8, 27),
        EndDate = new DateOnly(2027, 8, 29),
        FestivalImage = "https://images.unsplash.com/photo-1470229722913-7c0e2dbbafd?auto=format&fit=crop&w=1600&q=85"
    },
    new Festival
    {
        Id = 15,
        Name = "Decibel Outdoor",
        Location = "Hilvarenbeek",
        StartDate = new DateOnly(2027, 8, 27),
        EndDate = new DateOnly(2027, 8, 29),
        FestivalImage = "https://images.unsplash.com/photo-1501386761578-eac5c94b800a?auto=format&fit=crop&w=1600&q=85"
    }
);
    }

public DbSet<Wallet> Wallet { get; set; } = default!;

}

