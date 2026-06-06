using AppCore.Entities;
using AppCore.Enums;
using AppCore.Interfaces;
using Infrastructure.EntityFramework.Entities;
using Infrastructure.Security;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.EntityFramework.Context;

public class ParkingDbContext : IdentityDbContext<AppUser, AppRole, string>
{
    public ParkingDbContext()
    {
    }

    public ParkingDbContext(DbContextOptions<ParkingDbContext> options) : base(options)
    {
    }

    public DbSet<Vehicle> Vehicles { get; set; }
    public DbSet<ParkingGate> Gates { get; set; }
    public DbSet<ParkingSession> Sessions { get; set; }
    public DbSet<CameraCapture> CameraCaptures { get; set; }
    public DbSet<ParkingTariff> Tariffs { get; set; }
    public DbSet<RefreshToken> RefreshTokens { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            var env = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
            if (env != "Testing") optionsBuilder.UseSqlite("Data Source=parking.db");
        }
    }

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<AppUser>(entity =>
        {
            entity.Property(u => u.FirstName).HasMaxLength(100);
            entity.Property(u => u.LastName).HasMaxLength(100);
            entity.Property(u => u.Department).HasMaxLength(100);
            entity.Property(u => u.Status).HasConversion<string>();
            entity.HasIndex(u => u.Email).IsUnique();
        });

        builder.Entity<AppRole>(entity =>
        {
            entity.Property(r => r.Name).HasMaxLength(50);
            entity.Property(r => r.Description).HasMaxLength(200);
        });

        builder.Entity<Vehicle>(entity =>
        {
            entity.Property(v => v.LicensePlate).HasMaxLength(20);
            entity.Property(v => v.Brand).HasMaxLength(50);
            entity.Property(v => v.Color).HasMaxLength(30);
        });

        builder.Entity<ParkingGate>(entity =>
        {
            entity.Property(g => g.Name).HasMaxLength(50);
            entity.Property(g => g.Type).HasConversion<string>();
            entity.Property(g => g.Location).HasMaxLength(100);
            entity.HasMany(g => g.CameraCaptures)
                .WithOne(c => c.ParkingGate)
                .HasForeignKey(c => c.ParkingGateId);
        });

        builder.Entity<ParkingSession>(entity =>
        {
            entity.Property(s => s.GateName).HasMaxLength(50);
            entity.Property(s => s.ParkingFee).HasColumnType("decimal(18,2)");
            entity.HasOne(s => s.Vehicle)
                .WithMany(v => v.Sessions)
                .HasForeignKey(s => s.VehicleId);
        });

        builder.Entity<CameraCapture>(entity =>
        {
            entity.Property(c => c.GateName).HasMaxLength(50);
            entity.Property(c => c.LicensePlate).HasMaxLength(20);
            entity.Property(c => c.DetectedBrand).HasMaxLength(50);
            entity.Property(c => c.DetectedColor).HasMaxLength(30);
            entity.Property(c => c.ImagePath).HasMaxLength(200);
            entity.Property(c => c.Type).HasConversion<string>();
        });

        builder.Entity<ParkingTariff>(entity =>
        {
            entity.Property(t => t.Name).HasMaxLength(50);
            entity.Property(t => t.HourlyRate).HasColumnType("decimal(18,2)");
            entity.Property(t => t.DailyMaxRate).HasColumnType("decimal(18,2)");
            entity.Property(t => t.Type).HasConversion<string>();
        });

        builder.Entity<RefreshToken>(entity =>
        {
            entity.Property(t => t.UserId).HasMaxLength(450);
            entity.Property(t => t.Token).HasMaxLength(500);
        });

        var adminRole = new AppRole(UserRole.Administrator.ToString(), "Administrator systemu")
        {
            Id = "11111111-1111-1111-1111-111111111111",
            ConcurrencyStamp = "e37cbc5a-9d34-450e-b701-2ca7e5a1080b",
            NormalizedName = UserRole.Administrator.ToString().ToUpperInvariant()
        };

        var anonymousRole = new AppRole(UserRole.AnonymousUser.ToString(), "Użytkownik anonimowy")
        {
            Id = "22222222-2222-2222-2222-222222222222",
            ConcurrencyStamp = "2abdf7e2-601c-4b9d-bd61-52dc8e427a7e",
            NormalizedName = UserRole.AnonymousUser.ToString().ToUpperInvariant()
        };

        var registeredRole = new AppRole(UserRole.RegisteredUser.ToString(), "Użytkownik zarejestrowany")
        {
            Id = "33333333-3333-3333-3333-333333333333",
            ConcurrencyStamp = "3db01b81-1571-4475-8255-4b6ac16e8d88",
            NormalizedName = UserRole.RegisteredUser.ToString().ToUpperInvariant()
        };

        builder.Entity<AppRole>().HasData(adminRole, anonymousRole, registeredRole);

        var adminUser = new AppUser
        {
            Id = "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaaa",
            UserName = "admin@parking.local",
            NormalizedUserName = "ADMIN@PARKING.LOCAL",
            Email = "admin@parking.local",
            NormalizedEmail = "ADMIN@PARKING.LOCAL",
            EmailConfirmed = true,
            FirstName = "Anna",
            LastName = "Admin",
            FullName = "Anna Admin",
            Department = "Administration",
            Status = SystemUserStatus.Active,
            CreatedAt = new DateTime(2026, 5, 1, 8, 0, 0, DateTimeKind.Utc),
            PasswordHash = "AQAAAAIAAYagAAAAEB8MHhaQMwpgDolNaeHisbz3HjdG4i+K/Ne3tLVmIPtp+fEYsec/ZkQ11NMpBg1q7A==",
            SecurityStamp = "ADMIN-STAMP",
            ConcurrencyStamp = "ADMIN-CONCURRENCY"
        };

        var registeredUser = new AppUser
        {
            Id = "bbbbbbbb-bbbb-bbbb-bbbb-bbbbbbbbbbbb",
            UserName = "user@parking.local",
            NormalizedUserName = "USER@PARKING.LOCAL",
            Email = "user@parking.local",
            NormalizedEmail = "USER@PARKING.LOCAL",
            EmailConfirmed = true,
            FirstName = "Jan",
            LastName = "User",
            FullName = "Jan User",
            Department = "Customers",
            Status = SystemUserStatus.Active,
            CreatedAt = new DateTime(2026, 5, 2, 8, 0, 0, DateTimeKind.Utc),
            PasswordHash = "AQAAAAIAAYagAAAAELK9f5D80GZNWzvtdT0diayJ1YcRRZoQzuI6woGmRL/zVKd/3R+nW/GxMbd5bGknJg==",
            SecurityStamp = "USER-STAMP",
            ConcurrencyStamp = "USER-CONCURRENCY"
        };

        builder.Entity<AppUser>().HasData(adminUser, registeredUser);

        builder.Entity<IdentityUserRole<string>>().HasData(
            new IdentityUserRole<string>
            {
                UserId = adminUser.Id,
                RoleId = adminRole.Id
            },
            new IdentityUserRole<string>
            {
                UserId = registeredUser.Id,
                RoleId = registeredRole.Id
            });

        builder.Entity<ParkingGate>().HasData(
            new ParkingGate
            {
                Id = Guid.Parse("11111111-1111-1111-1111-111111111111"),
                Name = "Entry Gate",
                Type = GateType.Entry,
                Location = "Main Gate",
                IsOperational = false
            },
            new ParkingGate
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Name = "Exit Gate",
                Type = GateType.Exit,
                Location = "Back Gate",
                IsOperational = true
            });
    }
}