using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Product_Configurator_Backend.Models;
using Product_Configurator_Backend.Models.SuperAdmin;

namespace Product_Configurator_Backend.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options) { }

        public DbSet<ApplicationUser> Users { get; set; }  // Optional for extra fields
        public DbSet<UserLoginAudit> LoginAudits { get; set; }

        public DbSet<InternalDomain> InternalDomains { get; set; }

        public DbSet<AdminsByDomain> AdminsByDomain { get; set; }

        public DbSet<SystemSettings> SystemSettings { get; set; }

        public DbSet<AuditLog> AuditLogs { get; set; }



        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);
            builder.Entity<ApplicationUser>(entity =>
            {
                entity.ToTable("User_Registration"); // rename table
            });
        }
    }
}
