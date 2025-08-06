using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Domain.Entities
{
    public class Tb_BuyQuiz
    {
        [Key]
        public int Id { get; set; }

        [ForeignKey("Tb_User")]
        public int UserId { get; set; }

        [ForeignKey("Tb_Quiz")]
        public int QuizId { get; set; }

        public bool IsCompleted { get; set; } = false;

        public string? Status { get; set; }

        public DateTime PurchasedAt { get; set; } = DateTime.UtcNow;

        public virtual Tb_User? User { get; set; }
        public virtual Tb_Quiz? Quiz { get; set; }
    }

}
