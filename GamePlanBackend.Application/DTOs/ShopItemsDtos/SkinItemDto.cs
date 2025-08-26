using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.ShopItemsDtos
{
    public class SkinItemDto
    {
        public int Id { get; set; }
        public string Slug { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;

        public string Rarity { get; set; } = string.Empty;      
        public string RarityCode { get; set; } = string.Empty;  

        public int Price { get; set; }
        public int DiscountPercent { get; set; }
        public int FinalCoins { get; set; }                    

        public string ImageUrl { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        public string Badge { get; set; } = string.Empty;       
    }
}
