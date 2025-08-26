using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class MyQuizzesDto : QuizMetaDto
    {
        public string Slug { get; set; } = string.Empty;
        public int Progress { get; set; } = 0;
        public string Color { get; set; } = string.Empty;
        public int? noq { get; set; }
        public int heartCost { get; set; } 
    }
}
