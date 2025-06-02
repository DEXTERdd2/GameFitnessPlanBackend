using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Domain.Entities
{
    public class Tb_Payment
    {
        [Key]
        public int Id { get; set; }

        public int UserId { get; set; } 

        [ForeignKey("UserId")]
        public virtual Tb_User? User { get; set; }

        public string Email { get; set; } = string.Empty;

        public string? ChecklistName { get; set; } 

        public string? ToolName { get; set; } 

        public decimal Price { get; set; }

        public string Status { get; set; } = "Paid"; 

        public DateTime? CreatedAt { get; set; } = DateTime.UtcNow;

    }

}
