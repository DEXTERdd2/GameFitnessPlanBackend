using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Domain.Entities
{
    public class Tb_LeaderboardUser
    {
        public int Id { get; set; }

        public int UserId { get; set; }

        [ForeignKey("UserId")]
        public Tb_User? User { get; set; }
        public int Score { get; set; }
        public int XP { get; set; }
        public int Wins { get; set; }
        public DateTime LastUpdated { get; set; }

        //public virtual Tb_User? Tb_User { get; set; }


    }

}
