using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.QuizDtos
{
    public class BuyQuizByStripeDto
    {
        public int UserId { get; set; }
        //public string Email { get; set; } = string.Empty;
        public string QuizId { get; set; } = string.Empty;
        public int QuizPrice { get; set; }
    }

}
