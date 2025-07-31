using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class QuizMetaDto
    {
        public string Id { get; set; } = string.Empty; 
        public string QuizId { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Icon { get; set; } = string.Empty;
        public int HeartCost { get; set; } = 1;
        public List<QuestionDto> Questions { get; set; } = new List<QuestionDto>(); 

    }
}
