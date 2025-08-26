using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Domain.Entities
{
    public class Tb_LootboxOpenLog
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("UserId")]
        public int UserId { get; set; }  
        public virtual Tb_User? User { get; set; }

        [Required, MaxLength(100)]
        public string LootboxCode { get; set; } = "";  

        public DateTime OpenedAt { get; set; } = DateTime.UtcNow;  

        public bool PaidWithPoints { get; set; } 

        public int PointsSpent { get; set; }  

        public decimal UsdPaid { get; set; }  

        [ForeignKey("PaymentId")]
        public int? PaymentId { get; set; }
        public virtual Tb_Payment? Payment { get; set; } 

        public string RewardsJson { get; set; } = "[]"; 

        public string? DebugJson { get; set; }  
    }


}
