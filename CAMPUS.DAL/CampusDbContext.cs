using CAMPUS.DAL.Seed;
using CAMPUS.DOMAIN.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace CAMPUS.DAL
{
    public class CampusDbContext(DbContextOptions<CampusDbContext> options) : DbContext(options)
    {
        public DbSet<ServiceRequest> ServiceRequests => Set<ServiceRequest>();
        public DbSet<User> Users => Set<User>();
        public DbSet<Team> Teams => Set<Team>();
        public DbSet<Campus> Campuses => Set<Campus>();
        public DbSet<Category> Categories => Set<Category>();
        public DbSet<Comment> Comments => Set<Comment>();
        public DbSet<NotificationLog> NotificationLogs => Set<NotificationLog>();
        public DbSet<ServiceRequestImage> ServiceRequestImages => Set<ServiceRequestImage>();
        public DbSet<RequestEdit> RequestEdits => Set<RequestEdit>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Delete rules (C3)
            modelBuilder.Entity<ServiceRequest>(e =>
            {
                e.HasOne(r => r.Category).WithMany().HasForeignKey(r => r.CategoryId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.Campus).WithMany().HasForeignKey(r => r.CampusId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.Reporter).WithMany().HasForeignKey(r => r.ReporterId).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(r => r.AssignedTeam).WithMany().HasForeignKey(r => r.AssignedTeamId).OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Comment>(e =>
            {
                e.HasOne(c => c.ServiceRequest).WithMany(r => r.Comment).HasForeignKey(c => c.ServiceRequestId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(c => c.Author).WithMany().HasForeignKey(c => c.AuthorId).OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<User>()
                .HasOne(u => u.Team).WithMany(t => t.Members).HasForeignKey(u => u.TeamId).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<NotificationLog>()
                .HasOne<ServiceRequest>().WithMany().HasForeignKey(n => n.ServiceRequestId).OnDelete(DeleteBehavior.SetNull);

            // Unique values (C3). A unique index needs a max length in SQL Server.
            modelBuilder.Entity<User>(e => { e.Property(u => u.Email).HasMaxLength(200); e.HasIndex(u => u.Email).IsUnique(); });
            modelBuilder.Entity<Team>(e => { e.Property(t => t.Name).HasMaxLength(100); e.HasIndex(t => t.Name).IsUnique(); });
            modelBuilder.Entity<Campus>(e => { e.Property(c => c.Name).HasMaxLength(100); e.HasIndex(c => c.Name).IsUnique(); });
            modelBuilder.Entity<Category>(e => { e.Property(c => c.Name).HasMaxLength(100); e.HasIndex(c => c.Name).IsUnique(); });

            modelBuilder.Entity<User>(e =>
            {
                e.Property(u => u.Auth0Id).HasMaxLength(100);
                e.HasIndex(u => u.Auth0Id).IsUnique().HasFilter("[Auth0Id] IS NOT NULL");
            });

            modelBuilder.Entity<ServiceRequest>().ToTable(t =>
            {
                t.HasCheckConstraint("CK_ServiceRequests_Status", "[Status] BETWEEN 0 AND 2");
                t.HasCheckConstraint("CK_ServiceRequests_Priority", "[Priority] BETWEEN 0 AND 3");
                t.HasCheckConstraint("CK_ServiceRequests_ResolvedAt", "[Status] <> 2 OR [ResolvedAt] IS NOT NULL");
                t.HasCheckConstraint("CK_ServiceRequests_AssignedAt", "[AssignedTeamId] IS NULL OR [AssignedAt] IS NOT NULL");
            });
            modelBuilder.Entity<ServiceRequestImage>(e =>
            {
                e.HasOne(i => i.ServiceRequest)
                    .WithMany()
                    .HasForeignKey(i => i.ServiceRequestId)
                    .OnDelete(DeleteBehavior.Cascade);

                e.Property(i => i.FileName)
                    .HasMaxLength(255);

                e.Property(i => i.ContentType)
                    .HasMaxLength(100);
            });

            modelBuilder.Entity<NotificationLog>().ToTable(t =>
                t.HasCheckConstraint("CK_NotificationLogs_Type", "[Type] BETWEEN 0 AND 2"));

            modelBuilder.Entity<User>().ToTable(t =>
                t.HasCheckConstraint("CK_Users_Role", "[Role] BETWEEN 0 AND 3"));

            // NEW: extra indexes for the lists and the dashboard
            modelBuilder.Entity<ServiceRequest>().HasIndex(r => r.Status);
            modelBuilder.Entity<ServiceRequest>().HasIndex(r => r.CreatedAt);
            modelBuilder.Entity<Comment>().HasIndex(c => new { c.ServiceRequestId, c.CreatedAt });

            modelBuilder.Entity<ServiceRequestImage>(e =>
            {
                e.Property(i => i.FileName).HasMaxLength(255);
                e.Property(i => i.ContentType).HasMaxLength(100);
                e.HasOne(i => i.ServiceRequest)
                    .WithMany()
                    .HasForeignKey(i => i.ServiceRequestId)
                    .OnDelete(DeleteBehavior.Cascade);
                e.HasIndex(i => i.ServiceRequestId);
                e.ToTable(t => t.HasCheckConstraint("CK_ServiceRequestImages_ContentType",
                    "[ContentType] IN ('image/jpeg', 'image/png')"));
            });

            // Changes an employee proposed, waiting for the facilities manager's approval.
            modelBuilder.Entity<RequestEdit>(e =>
            {
                // Deleting a request (or an unused category or campus) also deletes its proposed changes.
                e.HasOne(x => x.ServiceRequest).WithMany().HasForeignKey(x => x.ServiceRequestId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Category).WithMany().HasForeignKey(x => x.CategoryId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.Campus).WithMany().HasForeignKey(x => x.CampusId).OnDelete(DeleteBehavior.Cascade);
                e.HasOne(x => x.ProposedBy).WithMany().HasForeignKey(x => x.ProposedById).OnDelete(DeleteBehavior.Restrict);
                e.HasOne(x => x.ReviewedBy).WithMany().HasForeignKey(x => x.ReviewedById).OnDelete(DeleteBehavior.Restrict);

                e.Property(x => x.Title).HasMaxLength(100);
                e.Property(x => x.Location).HasMaxLength(100);
                e.Property(x => x.Description).HasMaxLength(1000);

                // At most one pending edit per request, enforced by the database itself (NFR-06).
                e.HasIndex(x => x.ServiceRequestId).IsUnique().HasFilter("[Status] = 0");

                e.ToTable(t =>
                {
                    t.HasCheckConstraint("CK_RequestEdits_Status", "[Status] BETWEEN 0 AND 2");
                    t.HasCheckConstraint("CK_RequestEdits_Priority", "[Priority] BETWEEN 0 AND 3");
                    t.HasCheckConstraint("CK_RequestEdits_Reviewed", "[Status] = 0 OR [ReviewedAt] IS NOT NULL");
                });
            });

            SeedData.Apply(modelBuilder);
        }
    }
}
