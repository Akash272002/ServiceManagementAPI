using Microsoft.EntityFrameworkCore;
using ServiceManagementAPI.Models;

namespace ServiceManagementAPI.Data
{
    public class AppDbContext : DbContext

    {
        // it pass the database configuration to base for create that type of DbContext object
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // It tell how to represent the database table in project 

        public DbSet<Role> Roles { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<RefreshToken> RefreshTokens { get; set; }
        public DbSet<Customer> Customers { get; set; }
        public DbSet<ServiceRequest> ServiceRequests { get; set; }

        public DbSet<CustomerCommunication> CustomerCommunications { get; set; }
        public DbSet<WorkOrder> WorkOrders { get; set; }
        public DbSet<WorkOrderStatusHistory> WorkOrderStatusHistory { get; set; }

        public DbSet<WorkNote> WorkNotes { get; set; }

        public DbSet<PasswordResetOtp> PasswordResetOtps { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.RoleId);

            modelBuilder.Entity<RefreshToken>()
                .HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId);

            //Customr configuration
            modelBuilder.Entity<Customer>(entity =>
            {
                entity.HasKey(c => c.Id);// explicitly tell Id is PK - it not need it identify by name "Id"

                entity.HasIndex(c => c.CustomerCode)//unique index
                .IsUnique(); // CREATE UNIQUE INDEX [IX_Customers_CustomerCode] ON [Customers] ([CustomerCode]);

                entity.HasIndex(c => c.MobileNo) // filtered unique index
                .IsUnique() //CREATE UNIQUE INDEX [IX_Customers_MobileNo] ON [Customers] ([MobileNo]) WHERE [IsActive]=1;
                .HasFilter("[IsActive]=1");
            });

            // Customer sequence code generation
            modelBuilder.HasSequence<int>("CustomerCodeSequence")
                .StartsAt(1)
                .IncrementsBy(1);

            // Service requests configuration
            modelBuilder.Entity<ServiceRequest>(entity =>
            {
                entity.HasKey(sr => sr.Id);
                entity.HasIndex(sr => sr.RequestNumber).IsUnique();

                entity.HasOne(sr => sr.Customer)
                .WithMany()
                .HasForeignKey(sr => sr.CustomerId)
                .OnDelete(DeleteBehavior.Restrict);


                entity.HasOne(sr => sr.CreatedByUser)
                    .WithMany()
                    .HasForeignKey(sr => sr.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);


            });
            // Service request code generation
            modelBuilder.HasSequence<int>("ServiceRequestNumberSequence")
               .StartsAt(1)
               .IncrementsBy(1);

            // customer communication configuration
            modelBuilder.Entity<CustomerCommunication>(entity =>
            {
                entity.HasKey(cc => cc.Id);

                entity.HasOne(cc => cc.ServiceRequest)
                .WithMany()
                .HasForeignKey(cc => cc.ServiceRequestId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(cc => cc.CreatedByUser)
                .WithMany()
                .HasForeignKey(cc => cc.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            });

            // work order configuration
            modelBuilder.Entity<WorkOrder>(entity =>
            {
                entity.HasKey(wo => wo.Id);

                entity.HasIndex(wo => wo.WorkOrderNumber)
                .IsUnique();

                entity.HasIndex(wo => wo.ServiceRequestId)
                .IsUnique();

                entity.HasOne(wo => wo.ServiceRequest)
                .WithMany()
                .HasForeignKey(wo => wo.ServiceRequestId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(wo => wo.AssignedToUser)
                .WithMany()
                .HasForeignKey(wo => wo.AssignedToUserId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(wo => wo.CreatedByUser)
                .WithMany()
                .HasForeignKey(wo => wo.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.HasSequence<int>("WorkOrderNumberSequence")
    .StartsAt(1)
    .IncrementsBy(1);

            // Status history migrations
            modelBuilder.Entity<WorkOrderStatusHistory>(entity =>
            {
                entity.HasKey(h => h.id);

                entity.HasOne(h => h.WorkOrder)
                .WithMany()
                .HasForeignKey(h => h.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(h => h.ChangedByUser)
                .WithMany()
                .HasForeignKey(h => h.ChangedBy)
                .OnDelete(DeleteBehavior.Restrict);

            });

            modelBuilder.Entity<WorkNote>(entity =>
            {
                entity.HasKey(wn => wn.Id);

                entity.HasOne(wn => wn.WorkOrder)
                .WithMany()
                .HasForeignKey(wn => wn.WorkOrderId)
                .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(wn => wn.CreatedByUser)
                .WithMany()
                .HasForeignKey(wn => wn.CreatedBy)
                .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Role>().HasData(
                new Role
                {
                    Id = 1,
                    Name = "Admin"
                },
                new Role
                {
                    Id = 2,
                    Name = "Staff"
                },
                new Role
                {
                    Id = 3,
                    Name = "Employee"
                }
                );

            modelBuilder.Entity<PasswordResetOtp>(entity =>
            {
                entity.HasKey(pw => pw.Id);

                entity.HasOne(pw => pw.User)
                .WithMany()
                .HasForeignKey(pw => pw.UserId)
                .OnDelete(DeleteBehavior.Restrict);
            });
            }
    }
}
