using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Persistence
{
    public class MasterDbContext : DbContext
    {
        public MasterDbContext(DbContextOptions<MasterDbContext> options)
            : base(options)
        {
        }

        public DbSet<Organization> Organizations { get; set; }
        public DbSet<User> Users { get; set; }
        public DbSet<Org_Users> OrgUsers { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de la tabla Organizations
            modelBuilder.Entity<Organization>(entity =>
            {
                entity.ToTable("Organizations");
                entity.HasKey(o => o.OrganizationId);
                entity.Property(o => o.Name).IsRequired();
                entity.Property(o => o.SlugTenant).IsRequired();
            });

            // Configuración de la tabla Users
            modelBuilder.Entity<User>(entity =>
            {
                entity.ToTable("Users");
                entity.HasKey(u => u.UserId);
                entity.Property(u => u.Email).IsRequired();
                entity.Property(u => u.Password).IsRequired();
            });

            // Configuración de la tabla puente Org_Users
            modelBuilder.Entity<Org_Users>(entity =>
            {
                entity.ToTable("Org_Users");
                entity.HasKey(ou => ou.Id);

                // Relación OrgUser -> User (muchos OrgUser pertenecen a un User)
                entity.HasOne(ou => ou.User)
                      .WithMany(u => u.OrgUsers)
                      .HasForeignKey(ou => ou.UserId)
                      .OnDelete(DeleteBehavior.Restrict);

                // Relación OrgUser -> Organization (muchos OrgUser pertenecen a una Organization)
                entity.HasOne(ou => ou.Organization)
                      .WithMany(o => o.OrgUsers)
                      .HasForeignKey(ou => ou.OrganizationId)
                      .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
