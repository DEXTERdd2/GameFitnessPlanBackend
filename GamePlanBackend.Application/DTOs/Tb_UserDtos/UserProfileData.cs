using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class UserProfileData
    {
        public string Avatar { get; set; } = "default.png";
        public int Coins { get; set; }
        public int Hearts { get; set; }
        public int Xp { get; set; }
        public int StreakCount { get; set; } = 0;
        public DateTime? LastStreakClaimed { get; set; }
        public List<string> Notifications { get; set; } = new();
        public Inventory Inventory { get; set; } = new();
        public Stats Stats { get; set; } = new();
        public BehaviorDetail BehaviorDetail { get; set; } = new();
       
    }
}
