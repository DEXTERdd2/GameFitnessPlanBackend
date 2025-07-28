using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class DeductHeartsRequest
    {
        public int UserId { get; set; }
        public int HeartCost { get; set; }
    }

}
