using Fluent.Infrastructure.FluentModel;
using Microsoft.AspNet.Identity.EntityFramework;
using Microsoft.EntityFrameworkCore;
using MVCTask.Entity;

namespace MVCTask
{
    public class TrainerDbContext : IdentityDbContext<ApplicationUser>
    {

        public TrainerDbContext(DbContextOptions<TrainerDbContext> options) : base(options)
        {
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(TrainerDbContext).Assembly);
        }
        public DbSet<Trainer> Trainers { get; set; } = null!;
    }
    
}
