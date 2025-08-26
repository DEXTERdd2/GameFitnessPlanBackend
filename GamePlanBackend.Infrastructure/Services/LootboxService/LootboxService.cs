
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.LootboxDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.ILootboxService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.LootboxService
{
    public class LootboxService : ILootboxService
    {
        private readonly GamePlanBackendDbContext _context;

        public LootboxService(GamePlanBackendDbContext context)
        {
            _context = context;
        }


        public ResponseModel GetLootboxDetailsAsync()
        {
           
            var lootboxes = _context.Tb_Lootboxes
                .Where(l => l.IsActive)
                .Select(l => new LootboxDto
                {
                    Id = l.Id,
                    Title = l.Title,
                    ItemCategory = l.ItemCategory,
                    ItemRarity = l.ItemRarity,
                    Description = l.Description,
                    Icon = l.Icon,
                    PriceUsd = l.PriceUsd,
                    PriceCoins = l.PriceCoins,
                    IsActive = l.IsActive,
                    Outfits = l.Outfits,
                    Skins = l.Skins,
                    Emotes = l.Emotes,
                    PowerUps = l.PowerUps,
                    RulesJson = l.RulesJson,
                    FixedRewardsJson = l.FixedRewardsJson
                })
                .ToList();  

            if (lootboxes == null || lootboxes.Count == 0)
            {
                return new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "No lootboxes found.",
                    DataModel = null
                };
            }

            return new ResponseModel
            {
                IsError = false,
                ResponseMessage = "Lootbox details retrieved successfully.",
                DataModel = lootboxes 
            };
        }


        public ResponseModel OpenLootboxAsync(LootboxOpenLogRequestDto requestDto)
        {
            
            var user = _context.Tb_Users.FirstOrDefault(u => u.Id == requestDto.UserId);
            if (user == null)
            {
                return new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "User not found.",
                    DataModel = null
                };
            }

          
            var lootboxLog = new Tb_LootboxOpenLog
            {
                UserId = requestDto.UserId,
                LootboxCode = requestDto.LootboxCode,
                PaidWithPoints = requestDto.PaidWithPoints,
                PointsSpent = requestDto.PointsSpent,
                UsdPaid = requestDto.UsdPaid,
                RewardsJson = requestDto.RewardsJson,
                DebugJson = requestDto.DebugJson,
                OpenedAt = DateTime.UtcNow
            };

            _context.Tb_LootboxOpenLogs.Add(lootboxLog);
            _context.SaveChanges();

            return new ResponseModel
            {
                IsError = false,
                ResponseMessage = "Lootbox opened successfully.",
                DataModel = requestDto
            };
        }

      
        public ResponseModel GetLootboxOpenLogsAsync(int userId)
        {
            var lootboxLogs = _context.Tb_LootboxOpenLogs
                .Where(l => l.UserId == userId)
                .Select(l => new LootboxOpenLogListDto
                {
                    Id = l.Id,
                    LootboxCode = l.LootboxCode,
                    OpenedAt = l.OpenedAt,
                    PaidWithPoints = l.PaidWithPoints,
                    PointsSpent = l.PointsSpent,
                    UsdPaid = l.UsdPaid
                })
                .ToList();

            return new ResponseModel
            {
                IsError = false,
                ResponseMessage = "Lootbox open logs retrieved successfully.",
                DataModel = lootboxLogs
            };
        }
    }

}
