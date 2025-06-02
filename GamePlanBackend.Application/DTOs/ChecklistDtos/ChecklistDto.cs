using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.ChecklistDtos
{
    public class ChecklistDto
    {
        public int Id { get; set; }                 
        public string ChecklistId { get; set; } = null!;
        public string Title { get; set; } = null!;
        public string? Description { get; set; }
        public string? Icon { get; set; }
        public decimal Price { get; set; }
        public string? Type { get; set; }
        public string? Variant { get; set; }
        public DateTime CreatedAt { get; set; }
    }

}
