using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LootboxDtos
{
    public class LootboxOpenLogResponseDto
    {
        public int Id { get; set; }  
        public int UserId { get; set; }  
        public string LootboxCode { get; set; } = ""; 
        public DateTime OpenedAt { get; set; }  
        public bool PaidWithPoints { get; set; }  
        public int PointsSpent { get; set; }  
        public decimal UsdPaid { get; set; } 
        public string? PaymentRef { get; set; } 
        public string RewardsJson { get; set; } = "[]";  
        public string? DebugJson { get; set; }  
    }
}
