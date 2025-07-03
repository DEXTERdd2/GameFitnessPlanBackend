using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class UpdateUserProfileRequest
    {
        public int UserId { get; set; }
        public string? Username { get; set; }
        public UserProfileData? Profile { get; set; }
    }
}
