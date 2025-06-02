

namespace GamePlanBackend.Application.DTOs.UserChecklistProgressDtos
{
    public class UserChecklistProgressDto
    {
        public string ChecklistId { get; set; } = null!;
        public int ProgressCurrent { get; set; }
        public List<UserStepStatusDto> StepStatus { get; set; } = new();
    }
}
