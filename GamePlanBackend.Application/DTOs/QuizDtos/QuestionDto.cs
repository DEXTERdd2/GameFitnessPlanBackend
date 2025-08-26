using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_QuizDtos
{
    public class QuestionDto
    {
        public string Question { get; set; } = string.Empty;
        public string Dimension { get; set; } = string.Empty;
        public Dictionary<string, double> Weights { get; set; } = new();

        public List<string>? Options { get; set; } 
        public int? AnswerIndex { get; set; }
    }
}
