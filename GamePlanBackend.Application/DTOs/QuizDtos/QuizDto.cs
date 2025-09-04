

namespace GamePlanBackend.Application.DTOs.Tb_QuizDtos
{
    public class QuizDto
    {
        public int Id { get; set; }
        public string QuizId { get; set; } = string.Empty;
        public string QuizTitle { get; set; } = string.Empty;
        public string? QuizType { get; set; }
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public List<string>? Dimensions { get; set; }
        public List<string>? Archetypes { get; set; }
        public List<string>? AnswerOptions { get; set; }
        public List<int>? AnswerValues { get; set; }
        public List<QuestionDto>? Questions { get; set; }
        public ScoringLogicDto? ScoringLogic { get; set; }
        //public int UserId { get; set; }
    }

}
