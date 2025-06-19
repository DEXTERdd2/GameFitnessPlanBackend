using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Application.DTOs.AuthDtos
{
    public class OAuthLoginRequest
    {
        [EmailAddress]
        public string? Email { get; set; } = string.Empty;
    }
}
