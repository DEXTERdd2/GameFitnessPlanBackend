using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_SpinReward
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Tb_User")]
        public int UserId { get; set; }  
        public Tb_User? User { get; set; }  

        public string Label { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string? DataJson { get; set; }
        public DateTime SpinTime { get; set; } = DateTime.UtcNow;
    }
}
