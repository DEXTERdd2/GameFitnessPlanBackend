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
        public int QuizId { get; set; } 
        public int QuizPrice { get; set; }
    }

}
