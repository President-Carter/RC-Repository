using GlobalLogisticsManagementSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace GlobalLogisticsManagementSystem.Data
{
    public class LogisticsDbContext : DbContext
    {
        public LogisticsDbContext(DbContextOptions<LogisticsDbContext> options) : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Contract> Contracts { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // ========================================================
            // 🛡️ EXPLICIT SHIELD MAPPING TO PREVENT AZURE SCHEMA CLASHES
            // ========================================================

            // 1. Client Table Definition
            modelBuilder.Entity<Client>(entity =>
            {
                entity.ToTable("GLMS_Clients"); // Custom unique prefix shields against legacy tables
                entity.HasKey(e => e.ClientId);
                entity.Property(e => e.Name).IsRequired().HasMaxLength(150);
                entity.Property(e => e.ContactDetails).IsRequired().HasMaxLength(250);
                entity.Property(e => e.Region).IsRequired().HasMaxLength(100);
            });

            // 2. Contract Table Definition & One-to-Many Relationship
            modelBuilder.Entity<Contract>(entity =>
            {
                entity.ToTable("GLMS_Contracts");
                entity.HasKey(e => e.ContractId);
                entity.Property(e => e.ServiceLevel).IsRequired().HasMaxLength(50);
                entity.Property(e => e.SignedAgreementFileName).IsRequired().HasMaxLength(500);
                entity.Property(e => e.SignedAgreementFilePath).IsRequired().HasMaxLength(500);

                // Conversions for Enums to keep string readability in Azure SQL Server
                entity.Property(e => e.Status)
                      .HasConversion<string>()
                      .IsRequired();

                entity.HasOne(d => d.Client)
                      .WithMany(p => p.Contracts)
                      .HasForeignKey(d => d.ClientId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // 3. Service Request Table Definition & One-to-Many Relationship
            modelBuilder.Entity<ServiceRequest>(entity =>
            {
                entity.ToTable("GLMS_ServiceRequests");
                entity.HasKey(e => e.ServiceRequestId);
                entity.Property(e => e.Description).IsRequired().HasMaxLength(1000);
                entity.Property(e => e.Status).IsRequired().HasMaxLength(50);

                // Enforce strict high-precision decimal parameters for monetary properties
                entity.Property(e => e.CostInUsd).HasColumnType("decimal(18,2)");
                entity.Property(e => e.CostInZar).HasColumnType("decimal(18,2)");

                entity.HasOne(d => d.Contract)
                      .WithMany(p => p.ServiceRequests)
                      .HasForeignKey(d => d.ContractId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}
