
using System.ComponentModel.DataAnnotations;


namespace GamePlanBackend.Domain.Entities
{

    public class Tb_Lootbox
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Title { get; set; } = "";

        public int ItemCategory { get; set; }

        public int ItemRarity { get; set; }

        [MaxLength(400)]
        public string Description { get; set; } = "";  

        [MaxLength(255)]
        public string? Icon { get; set; } = "";  

        public decimal PriceUsd { get; set; } = 99;  

        public int? PriceCoins { get; set; }  

        public bool IsActive { get; set; } = true;

       
        public int Outfits { get; set; } = 0;  
        public int Skins { get; set; } = 0;   
        public int Emotes { get; set; } = 0;   
        public int PowerUps { get; set; } = 0; 

      
        public string RulesJson { get; set; } = "[]";  
        public string FixedRewardsJson { get; set; } = "[]";  
    }


}
