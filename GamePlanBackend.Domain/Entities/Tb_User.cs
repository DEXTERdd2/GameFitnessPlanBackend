using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(255)]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(50)]
        public string? Username { get; set; }
        public string? Avatar { get; set; }
        public int XP { get; set; } = 0;
        public int Points { get; set; } = 0;
        public int Hearts { get; set; } = 3; 
        public DateTime? LastLifeClaimed { get; set; } 
        public int StreakCount { get; set; } = 0;
        public DateTime? LastStreakClaimed { get; set; }

        public DateTime? DoubleXpActiveUntil { get; set; }
        public DateTime? UnlimitedLivesUntil { get; set; }

        public string? ProfileJson { get; set; }

        public DateTime? DateOfBirth { get; set; }
        public bool IsFirstTime { get; set; } = true;
        public string? ResultData { get; set; }
        public bool IsEmailVerified { get; set; } = false;
        public string? EmailVerificationToken { get; set; }
        public DateTime? EmailVerificationExpiry { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResetCodeExpiry { get; set; }
        public string? ResetCode { get; set; }

       
    }

}
