using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LeaderboardUserDtos
{
    public class LeaderboardTop3Dto
    {
        public int Rank { get; set; }
        public string? Username { get; set; }
        public int PointsRequired { get; set; }
        public int Wins { get; set; }
    }

}
