using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.PaymentDtos
{
    public class QuizFrenzyPaymentSaveDto
    {
        public int UserId { get; set; }
        public string? ProductName { get; set; } 
        public decimal Price { get; set; } 
        public string? Status { get; set; } = "Paid"; 
        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow; 
    }
}
