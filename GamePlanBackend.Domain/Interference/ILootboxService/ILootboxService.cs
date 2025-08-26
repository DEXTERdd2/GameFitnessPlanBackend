using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LootboxDtos;

namespace GamePlanBackend.Domain.Interference.ILootboxService
{
    public interface ILootboxService
    {
        ResponseModel GetLootboxDetailsAsync();  
        ResponseModel OpenLootboxAsync(LootboxOpenLogRequestDto requestDto);  
        ResponseModel GetLootboxOpenLogsAsync(int userId);  
    }

}
