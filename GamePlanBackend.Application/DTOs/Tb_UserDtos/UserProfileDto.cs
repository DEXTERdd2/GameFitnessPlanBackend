

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class UserProfileDto
    {
        public int Id { get; set; }
        public string Username { get; set; } = string.Empty;
        public UserProfileData Profile { get; set; } = new();
    }
}
