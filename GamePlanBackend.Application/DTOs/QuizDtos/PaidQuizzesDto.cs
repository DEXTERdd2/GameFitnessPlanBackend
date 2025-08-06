using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class PaidQuizzesDto : QuizMetaDto
    {
        public string Price { get; set; } = string.Empty;
        public string Tag { get; set; } = string.Empty;
        public string Color { get; set; } = string.Empty;
    }
}
