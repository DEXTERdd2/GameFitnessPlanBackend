using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class UserAssetsDto
    {
        public string Username { get; set; } = string.Empty;
        public int Points { get; set; }
        public int Hearts { get; set; }
        public string? NextHeartRefill { get; set; } = "00:00:00";
    }

}
