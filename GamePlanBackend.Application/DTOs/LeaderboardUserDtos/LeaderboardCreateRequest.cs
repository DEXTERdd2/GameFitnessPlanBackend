using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LeaderboardUserDtos
{
    public class LeaderboardCreateRequest
    {
        public int UserId { get; set; }
        public int Score { get; set; }
        public int XP { get; set; }
        public int Wins { get; set; }
    }
}
