
using CampusEventRequest.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace CampusEventRequest.Data
{
    public class ApplicationDbContext
        : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database Tables

        public DbSet<EventCategory> EventCategories { get; set; }

        public DbSet<Venue> Venues { get; set; }

        public DbSet<EventRequest> EventRequests { get; set; }

        public DbSet<RequestStatusHistory> RequestStatusHistories { get; set; }

        public DbSet<SupportingDocument> SupportingDocuments { get; set; }

        public DbSet<Notification> Notifications { get; set; }

        public DbSet<SystemSetting> SystemSettings { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // Event Request - User

            builder.Entity<EventRequest>()
                .HasOne(e => e.User)
                .WithMany()
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Event Request - Category

            builder.Entity<EventRequest>()
                .HasOne(e => e.EventCategory)
                .WithMany()
                .HasForeignKey(e => e.EventCategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            // Event Request - Venue

            builder.Entity<EventRequest>()
                .HasOne(e => e.Venue)
                .WithMany()
                .HasForeignKey(e => e.VenueId)
                .OnDelete(DeleteBehavior.Restrict);

            // Request Status History - Event Request

            builder.Entity<RequestStatusHistory>()
                .HasOne(h => h.EventRequest)
                .WithMany(e => e.RequestStatusHistories)
                .HasForeignKey(h => h.EventRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Request Status History - Reviewer

            builder.Entity<RequestStatusHistory>()
                .HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Supporting Document - Event Request

            builder.Entity<SupportingDocument>()
                .HasOne(d => d.EventRequest)
                .WithMany(e => e.SupportingDocuments)
                .HasForeignKey(d => d.EventRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Supporting Document - Uploaded By

            builder.Entity<SupportingDocument>()
                .HasOne(d => d.UploadedByUser)
                .WithMany()
                .HasForeignKey(d => d.UploadedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Notification - User

            builder.Entity<Notification>()
                .HasOne(n => n.User)
                .WithMany()
                .HasForeignKey(n => n.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notification - Event Request

            builder.Entity<Notification>()
                .HasOne(n => n.EventRequest)
                .WithMany()
                .HasForeignKey(n => n.EventRequestId)
                .OnDelete(DeleteBehavior.Cascade);

            // Notification Index

            builder.Entity<Notification>()
                .HasIndex(n => new
                {
                    n.UserId,
                    n.IsRead,
                    n.CreatedAt

            
                });

                builder.Entity<SystemSetting>().HasData(
            new SystemSetting
            {
                SystemSettingId = 1,
                InstitutionName = "Divine Word College of Calapan, Inc.",
                OfficeName = "Student Affairs Office",
                SystemName = "Campus Event Request",
                AcceptEventRequests = true
            });
        }
    }
}
