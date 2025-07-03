using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace GamePlanBackend.Application.DTOs.Tb_UserDtos
{
    public class Inventory
    {
        public List<string> Outfits { get; set; } = new();
        public List<string> Skins { get; set; } = new();
        public List<string> Emotes { get; set; } = new();
        public List<string> PowerUps { get; set; } = new();
    }
}
