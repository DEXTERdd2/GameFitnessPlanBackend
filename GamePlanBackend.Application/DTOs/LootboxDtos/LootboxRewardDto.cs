using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.LootboxDtos
{
    public class LootboxRewardDto
    {
        public int ShopItemId { get; set; }  
        public string Name { get; set; } = "";
        public int Category { get; set; }
        public int Rarity { get; set; }
        public int Quantity { get; set; }  
        public int? ResolvedAmount { get; set; }  
        public string? AssetKey { get; set; }  
    }

}
