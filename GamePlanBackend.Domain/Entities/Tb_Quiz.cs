using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Domain.Entities
{
    public class Tb_Quiz
    {
        [Key]
        public int Id { get; set; }

        public string? QuizId { get; set; } 

        [Required]
        public string QuizTitle { get; set; } = string.Empty;

        public string? Description { get; set; }

        public string? Icon { get; set; }

        public string? Dimensions { get; set; }
        public string? Archetypes { get; set; }
        public string? AnswerOptions { get; set; }
        public string? AnswerValues { get; set; }
        public bool IsRecommended { get; set; } = false; 
        public string? Questions { get; set; }
        public string? ScoringLogic { get; set; }
        public string?  QuizType { get; set; }
        public int HeartCost { get; set; } = 1;
        public string? Price { get; set; }
        public string? Tag { get; set; }
        public string? Color { get; set; }
        public int? Progress { get; set; } = 0; 
        public bool Locked { get; set; }
        public bool IsFreeQuiz { get; set; } = false;
        public bool IsPaidQuiz { get; set; } = false; 
        public int? NOQ { get; set; }
        public DateTime? LastPlayedAtUtc { get; set; }  
        public DateTime? NextPlayableAtUtc { get; set; }

        [ForeignKey("User")]
        public int UserId { get; set; }

        public virtual Tb_User? User { get; set; }

        public string? ResultData { get; set; }
    }

}
