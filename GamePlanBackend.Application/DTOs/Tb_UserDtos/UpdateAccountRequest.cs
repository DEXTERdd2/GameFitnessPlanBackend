

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class UpdateAccountRequest
    {
        public int UserId { get; set; }
       
        public string? NewEmail { get; set; }
        public string? EmailPassword { get; set; }
        public string? CurrentPassword { get; set; }
        public string? NewPassword { get; set; }
        public string? ConfirmPassword { get; set; }
    }

}
