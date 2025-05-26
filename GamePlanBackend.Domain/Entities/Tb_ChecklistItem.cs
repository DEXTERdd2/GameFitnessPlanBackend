using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_ChecklistItem
    {
        [Key]
        public int Id { get; set; }

        [Required]
        [ForeignKey("Tb_Checklist")]
        public int ChecklistId { get; set; }
        public virtual Tb_Checklist? Checklist { get; set; }

        public string? Text { get; set; }

        public bool IsCheckedByDefault { get; set; } = false;
    }
}
