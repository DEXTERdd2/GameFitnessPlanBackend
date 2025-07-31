using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
   public class ResultQuizPointsDto
    {
        public int UserId { get; set; }
        public string QuizId { get; set; } = string.Empty;  
        public int PointsToAdd { get; set; }
    }
}
