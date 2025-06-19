using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.AuthDtos
{
    public class UpdateProfileRequest
    {
        public int UserId { get; set; }

        [Required, MaxLength(50)]
        public string DisplayName  { get; set; } = string.Empty;

        [Column(TypeName = "date")]
        public DateTime? DateOfBirth { get; set; }
    }

}
