using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_QuizDtos
{
    public class ScoringLogicDto
    {
        public bool Normalize { get; set; }
        public string TieBreaker { get; set; } = string.Empty;
    }
}
