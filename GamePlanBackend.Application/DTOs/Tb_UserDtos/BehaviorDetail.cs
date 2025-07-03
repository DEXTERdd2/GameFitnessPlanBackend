using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class BehaviorDetail
    {
        public int MotivationCycle { get; set; }
        public int DecisionEconomy { get; set; }
        public int FeedbackLoop { get; set; }
        public int IdentityIntegration { get; set; }
        public int ConstraintNavigation { get; set; }
    }
}
