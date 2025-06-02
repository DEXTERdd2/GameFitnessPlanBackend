namespace GamePlanBackend.Application.DTOs.AuthDtos
{
    public class LoginResponse
    {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Token { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }

        public List<PaidItemDto> PaidItems { get; set; } = new List<PaidItemDto>();
    }
}
