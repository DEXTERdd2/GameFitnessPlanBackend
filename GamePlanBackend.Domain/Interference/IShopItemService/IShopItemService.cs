using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamePlanBackend.Application.Common.ResponseType;

namespace GamePlanBackend.Domain.Interference.IShopItemService
{
    public interface IShopItemService
    {
        ResponseModel GetSkins();
        ResponseModel GetOutfits();
        ResponseModel GetEmotes();

        ResponseModel GetItemBySlug(string slug); 
    }
}
