using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LeaderboardUserDtos
{
    public class LeaderboardSummaryDto
    {
        public int PointsToday { get; set; }
        public int TotalUsers { get; set; }
        public string? TimeRemaining { get; set; }
    }
}
