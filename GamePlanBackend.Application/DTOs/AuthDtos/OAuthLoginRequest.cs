using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Application.DTOs.AuthDtos
{
    public class OAuthLoginRequest
    {
     
        public string? IdToken { get; set; } = string.Empty;
        public string? Provider { get; set; } = string.Empty;
    }
}
