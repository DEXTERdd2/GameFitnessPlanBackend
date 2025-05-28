namespace GamePlanBackend.Application.DTOs.QuizResultDtos
{
    public class QuizResultResponse
    {
        public int userId { get; set; }
        public string quizTitle { get; set; }
        public DateTime? createdAt { get; set; } = null;
    }
}
