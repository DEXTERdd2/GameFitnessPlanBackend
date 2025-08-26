using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LootboxDtos
{
    public class LootboxDto
    {
        public int Id { get; set; }  
        public string Title { get; set; } = "";  
        public int ItemCategory { get; set; } 
        public int ItemRarity { get; set; } 

        public string Description { get; set; } = "";  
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
