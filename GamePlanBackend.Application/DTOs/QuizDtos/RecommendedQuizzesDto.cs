using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class RecommendedQuizzesDto : QuizMetaDto
    {
        public string Tag { get; set; } = string.Empty;
        public bool Locked { get; set; } = true;
        public string ButtonColor { get; set; } = string.Empty;
        public string TextColor { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }
}
