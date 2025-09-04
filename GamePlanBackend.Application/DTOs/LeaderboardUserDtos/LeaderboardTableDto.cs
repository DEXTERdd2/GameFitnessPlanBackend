using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LeaderboardUserDtos
{
    public class LeaderboardTableDto
    {
        public int Rank { get; set; }
        public string? Username { get; set; }
        public int Score { get; set; }
        public int Points { get; set; }
        public int Wins { get; set; }
        public string? Avatar { get; set; }
    }
}
