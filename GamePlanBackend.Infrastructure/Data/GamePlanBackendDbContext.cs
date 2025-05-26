using GamePlanBackend.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace GamePlanBackend.Infrastructure.Data
{
   public class GamePlanBackendDbContext: DbContext
    {
        public GamePlanBackendDbContext(DbContextOptions<GamePlanBackendDbContext> options)
            : base(options)
        {
        }
        public DbSet<Tb_User> Tb_Users { get; set; }
        public DbSet<Tb_PurchasedItem> Tb_PurchasedItems { get; set; }
        public DbSet<Tb_Checklist> Tb_Checklists { get; set; }
        public DbSet<Tb_ChecklistItem> Tb_ChecklistItems { get; set; }
        public DbSet<Tb_MicroTool> Tb_MicroTools { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            // Add any additional configuration here
        }
    }
    
}

