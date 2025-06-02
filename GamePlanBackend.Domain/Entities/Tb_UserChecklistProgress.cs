using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Domain.Entities
{
    public class Tb_UserChecklistProgress
    {
        [Key]
        public int Id { get; set; }

       
        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public virtual Tb_User? User { get; set; }

        
        public int ChecklistId { get; set; }

        [ForeignKey("ChecklistId")]
        public virtual Tb_Checklist? Checklist { get; set; }

        public int ProgressCurrent { get; set; }  

        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    }
}
