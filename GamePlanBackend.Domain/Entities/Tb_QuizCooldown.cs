using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{
    public class Tb_QuizCooldown
    {
        [Key]
        public int Id { get; set; }


        [ForeignKey("Tb_User")]
        public int UserId { get; set; }                 

        [ForeignKey("Tb_Quiz")]
        public string QuizId { get; set; } = string.Empty;    

   
        public DateTime LastPlayedAtUtc { get; set; }
      
        public DateTime NextPlayableAtUtc { get; set; }

       
        public virtual Tb_User? Tb_User { get; set; }
        public virtual Tb_Quiz? Tb_Quiz { get; set; }
    }

}
