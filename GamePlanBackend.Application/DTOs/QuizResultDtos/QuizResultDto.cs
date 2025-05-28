

namespace GamePlanBackend.Application.DTOs.QuizResultDtos
{
    public class QuizResultDto
    {
        public int UserId { get; set; }
        public string QuizTitle { get; set; } = string.Empty;
        public string ResultData { get; set; } = string.Empty;
        public DateTime? CreatedAt { get; set; }  
    }

}
