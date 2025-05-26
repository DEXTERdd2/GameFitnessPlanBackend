using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_Checklist
    {
        [Key]
        public int Id { get; set; }

        public string? Slug { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public virtual ICollection<Tb_ChecklistItem>? Items { get; set; }
    }
}
