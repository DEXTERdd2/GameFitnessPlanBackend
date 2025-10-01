

namespace GamePlanBackend.Application.DTOs.QuizCooldownDtos
{
    public class StartCooldownDto
    {
        public int UserId { get; set; }           
        public string QuizId { get; set; } = "";  
    }
}
