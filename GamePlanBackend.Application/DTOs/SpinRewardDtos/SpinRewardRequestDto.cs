using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;

namespace GamePlanBackend.Application.DTOs.SpinRewardDtos
{
    public class SpinRewardRequestDto
    {
        public int UserId { get; set; }

        [FromForm(Name = "Reward")]
        public string? RewardJson { get; set; }

        [NotMapped]
        
        public SpinRewardDto? Reward
        {
            get
            {
                if (string.IsNullOrEmpty(RewardJson))
                    return null;

                try
                {
                    // Deserialize the JSON string to an object
                    return JsonConvert.DeserializeObject<SpinRewardDto>(RewardJson);
                }
                catch (JsonReaderException ex)
                {
                    Console.WriteLine($"Error deserializing RewardJson: {ex.Message}");
                    return null;
                }
            }
        }
    }
}
