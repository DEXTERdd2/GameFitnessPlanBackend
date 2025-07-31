using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class BuyQuizByPoints
    {
        public int UserId { get; set; }
        public string QuizId { get; set; } = string.Empty; 
        public int QuizPrice { get; set; }
    }

}
