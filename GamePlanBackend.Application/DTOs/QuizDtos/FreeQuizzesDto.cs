using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class FreeQuizzesDto : QuizMetaDto
    {
        public int HeartCost { get; set; } = 1;
        public string Color { get; set; } = string.Empty;
    }
}
