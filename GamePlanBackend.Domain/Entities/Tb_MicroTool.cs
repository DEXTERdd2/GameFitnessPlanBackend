using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
   public class Tb_MicroTool
    {
        [Key]
        public int Id { get; set; }

        public string? Slug { get; set; }

        public string? Title { get; set; }

        public string? Description { get; set; }

        public string? ToolType { get; set; } // "calculator", "form", etc.
    }
}
