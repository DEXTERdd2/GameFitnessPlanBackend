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
        public DbSet<Tb_Quiz> Tb_Quizzes { get; set; }
        public DbSet<Tb_Checklist> Tb_Checklists { get; set; }
        public DbSet<Tb_QuizResult> Tb_QuizResults { get; set; }
        public DbSet<Tb_UserChecklistProgress> Tb_UserChecklistProgresses { get; set; }
        public DbSet<Tb_Payment> Tb_Payments { get; set; }
        public DbSet<Tb_SpinReward> Tb_SpinRewards { get; set; }
        public DbSet<Tb_BuyQuiz> Tb_BuyQuizzes { get; set; }


        //public DbSet<Tb_LeaderboardUser> Tb_LeaderboardUsers { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            
        }
    }
    
}

