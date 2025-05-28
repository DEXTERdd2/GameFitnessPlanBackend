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

        public string? LifestyleTag { get; set; }

        public string? PhysioTag { get; set; }

        public string? BehaviorTag { get; set; }

        public string? ProfileJson { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? ResetCodeExpiry { get; set; }
        public string? ResetCode { get; set; }

        //[JsonIgnore]
        //public virtual ICollection<Tb_UserChecklist>? UserChecklists { get; set; }

        //[JsonIgnore]
        //public virtual ICollection<Tb_Microtransaction>? Microtransactions { get; set; }
    }

}
