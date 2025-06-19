

namespace GamePlanBackend.Application.DTOs.SpinRewardDtos
{
    public class SpinRewardResponseDto
    {
        public int Id { get; set; }
        public string Label { get; set; }
        public string Type { get; set; }
        public string? DataJson { get; set; }
        public DateTime SpinTime { get; set; }
    }
}
