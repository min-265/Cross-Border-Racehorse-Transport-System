using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using HorseTransport.DataAccess.Entities;

namespace HorseTransport.DataAccess.Context;

public class HorseTransportDbContext : DbContext
{
    public HorseTransportDbContext()
    {
    }

    public HorseTransportDbContext(DbContextOptions<HorseTransportDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Role> Roles { get; set; } = null!;
    public virtual DbSet<User> Users { get; set; } = null!;
    public virtual DbSet<Horse> Horses { get; set; } = null!;
    public virtual DbSet<Shipment> Shipments { get; set; } = null!;
    public virtual DbSet<ShipmentHorse> ShipmentHorses { get; set; } = null!;
    public virtual DbSet<ShipmentBookingRevision> ShipmentBookingRevisions { get; set; } = null!;
    public virtual DbSet<Regulation> Regulations { get; set; } = null!;
    public virtual DbSet<TransportDocument> TransportDocuments { get; set; } = null!;
    public virtual DbSet<DocumentApproval> DocumentApprovals { get; set; } = null!;

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            IConfiguration config = new ConfigurationBuilder()
                .SetBasePath(AppContext.BaseDirectory)
                .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
                .Build();
            string? strConn = config["ConnectionStrings:DefaultConnection"];
            optionsBuilder.UseSqlServer(strConn);
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // 1. Role
        modelBuilder.Entity<Role>(entity =>
        {
            entity.ToTable("Role");
            entity.HasKey(e => e.RoleId);
            entity.Property(e => e.RoleName).HasMaxLength(50).IsRequired();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.HasIndex(e => e.RoleName).IsUnique();
        });

        // 2. User
        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.FullName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Email).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Phone).HasMaxLength(20);
            entity.Property(e => e.PasswordHash).HasMaxLength(255).IsRequired();
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("active");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasIndex(e => e.Email).IsUnique();

            entity.HasOne(d => d.Role)
                .WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 3. Horse
        modelBuilder.Entity<Horse>(entity =>
        {
            entity.ToTable("Horse");
            entity.HasKey(e => e.HorseId);
            entity.Property(e => e.Name).HasMaxLength(100).IsRequired();
            entity.Property(e => e.Breed).HasMaxLength(100);
            entity.Property(e => e.Gender).HasMaxLength(20).HasDefaultValue("gelding");
            entity.Property(e => e.MicrochipNo).HasMaxLength(50);
            entity.Property(e => e.PassportNo).HasMaxLength(50);
            entity.Property(e => e.Color).HasMaxLength(100);
            entity.Property(e => e.Weight).HasMaxLength(50);
            entity.Property(e => e.MedicalStatus).HasMaxLength(255);
            entity.Property(e => e.Status).HasMaxLength(20).HasDefaultValue("active");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasIndex(e => e.MicrochipNo).IsUnique();
            entity.HasIndex(e => e.PassportNo).IsUnique();

            entity.HasOne(d => d.Owner)
                .WithMany(p => p.Horses)
                .HasForeignKey(d => d.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 4. Shipment
        modelBuilder.Entity<Shipment>(entity =>
        {
            entity.ToTable("Shipment");
            entity.HasKey(e => e.ShipmentId);
            entity.Property(e => e.ContactName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ContactPhone).HasMaxLength(20).IsRequired();
            entity.Property(e => e.ContactEmail).HasMaxLength(150).IsRequired();
            entity.Property(e => e.ContactAddress).HasMaxLength(255);
            entity.Property(e => e.OriginLocation).HasMaxLength(255).IsRequired();
            entity.Property(e => e.DestinationLocation).HasMaxLength(255).IsRequired();
            entity.Property(e => e.TransportMode).HasMaxLength(20).HasDefaultValue("air");
            entity.Property(e => e.BookingType).HasMaxLength(30).HasDefaultValue("dedicated_charter");
            entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("requested");
            entity.Property(e => e.RejectionReason).HasMaxLength(500);
            entity.Property(e => e.ChangeRequestNotes).HasMaxLength(500);

            entity.Property(e => e.StallUnitPrice).HasPrecision(15, 2);
            entity.Property(e => e.TransportCost).HasPrecision(15, 2);
            entity.Property(e => e.InsuranceFee).HasPrecision(15, 2).HasDefaultValue(0);
            entity.Property(e => e.TotalCost).HasPrecision(15, 2).HasDefaultValue(0);

            entity.Property(e => e.RequestedDate).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            entity.Property(e => e.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.Customer)
                .WithMany(p => p.CustomerShipments)
                .HasForeignKey(d => d.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Requester)
                .WithMany(p => p.RequestedShipments)
                .HasForeignKey(d => d.RequestedBy)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Approver)
                .WithMany(p => p.ApprovedShipments)
                .HasForeignKey(d => d.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 5. ShipmentHorse
        modelBuilder.Entity<ShipmentHorse>(entity =>
        {
            entity.ToTable("ShipmentHorse");
            entity.HasKey(e => e.ShipmentHorseId);
            entity.Property(e => e.StallNumber).HasMaxLength(20);
            entity.Property(e => e.DeclaredCurrency).HasMaxLength(3).HasDefaultValue("VND");
            entity.Property(e => e.InsurancePackage).HasMaxLength(30).HasDefaultValue("basic");
            entity.Property(e => e.InsurancePolicyVersion).HasMaxLength(30).HasDefaultValue("equine-v1");
            entity.Property(e => e.Notes).HasMaxLength(255);

            entity.Property(e => e.DeclaredValue).HasPrecision(15, 2).HasDefaultValue(0);
            entity.Property(e => e.ExchangeRate).HasPrecision(18, 6).HasDefaultValue(1.0m);
            entity.Property(e => e.DeclaredValueVnd).HasPrecision(15, 2).HasDefaultValue(0);
            entity.Property(e => e.InsuranceFee).HasPrecision(15, 2).HasDefaultValue(0);
            entity.Property(e => e.MaxCompensation).HasPrecision(15, 2).HasDefaultValue(50000000);

            entity.HasIndex(e => new { e.ShipmentId, e.HorseId }).IsUnique();

            entity.HasOne(d => d.Shipment)
                .WithMany(p => p.ShipmentHorses)
                .HasForeignKey(d => d.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Horse)
                .WithMany(p => p.ShipmentHorses)
                .HasForeignKey(d => d.HorseId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 6. ShipmentBookingRevision
        modelBuilder.Entity<ShipmentBookingRevision>(entity =>
        {
            entity.ToTable("ShipmentBookingRevision");
            entity.HasKey(e => e.RevisionId);
            entity.Property(e => e.PreviousBookingType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.BookingType).HasMaxLength(30).IsRequired();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.Shipment)
                .WithMany(p => p.BookingRevisions)
                .HasForeignKey(d => d.ShipmentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Changer)
                .WithMany()
                .HasForeignKey(d => d.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 7. Regulation
        modelBuilder.Entity<Regulation>(entity =>
        {
            entity.ToTable("Regulation");
            entity.HasKey(e => e.RegulationId);
            entity.Property(e => e.Country).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DocumentType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.IsMandatory).HasDefaultValue(true);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
        });

        // 8. TransportDocument
        modelBuilder.Entity<TransportDocument>(entity =>
        {
            entity.ToTable("TransportDocument");
            entity.HasKey(e => e.DocumentId);
            entity.Property(e => e.DocType).HasMaxLength(100).IsRequired();
            entity.Property(e => e.DocNumber).HasMaxLength(100);
            entity.Property(e => e.FileUrl).HasMaxLength(500).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("submitted");
            entity.Property(e => e.ReviewerNotes).HasMaxLength(500);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.Shipment)
                .WithMany(p => p.TransportDocuments)
                .HasForeignKey(d => d.ShipmentId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Horse)
                .WithMany(p => p.TransportDocuments)
                .HasForeignKey(d => d.HorseId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(d => d.Regulation)
                .WithMany(p => p.TransportDocuments)
                .HasForeignKey(d => d.RegulationId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(d => d.Uploader)
                .WithMany(p => p.UploadedDocuments)
                .HasForeignKey(d => d.UploadedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // 9. DocumentApproval
        modelBuilder.Entity<DocumentApproval>(entity =>
        {
            entity.ToTable("DocumentApproval");
            entity.HasKey(e => e.ApprovalId);
            entity.Property(e => e.AuthorityName).HasMaxLength(150).IsRequired();
            entity.Property(e => e.Status).HasMaxLength(30).HasDefaultValue("pending");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            entity.HasOne(d => d.Document)
                .WithMany(p => p.DocumentApprovals)
                .HasForeignKey(d => d.DocumentId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(d => d.Approver)
                .WithMany(p => p.DocumentApprovals)
                .HasForeignKey(d => d.ApprovedBy)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
