using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ShopItemsDtos;
using Microsoft.EntityFrameworkCore;
using GamePlanBackend.Infrastructure.Data;
using GamePlanBackend.Domain.Interference.IShopItemService;

namespace GamePlanBackend.Application.Services
{
    public class ShopItemService : IShopItemService
    {
        private readonly GamePlanBackendDbContext _context;

        public ShopItemService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel GetSkins()
        {
            try
            {
                var data = _context.ShopItems
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .Include(x => x.Rarity)
                    .Where(x => x.Category.Code == "skin")
                    .Select(x => new SkinItemDto
                    {
                        Id = x.Id,
                        Slug = x.Slug,
                        Title = x.Title,

                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,

                        Price = x.Coins,
                        DiscountPercent = x.DiscountPercent,
                        FinalCoins = x.Coins - (x.Coins * x.DiscountPercent / 100),

                        ImageUrl = x.ImageUrl,
                        Description = x.Description,

                        Badge = x.DiscountPercent > 0
                            ? $"{x.DiscountPercent}%"
                            : x.Rarity.Name.ToUpper()
                    })
                    .ToList();

                return ResponseData.GetSuccessResponse(data, "Skins fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching skins", ex.Message);
            }
        }

        public ResponseModel GetOutfits()
        {
            try
            {
                var data = _context.ShopItems
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .Include(x => x.Rarity)
                    .Where(x => x.Category.Code == "outfit")
                    .Select(x => new OutfitItemDto
                    {
                        Id = x.Id,
                        Slug = x.Slug,
                        Title = x.Title,

                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,

                        Price = x.Coins,
                        DiscountPercent = x.DiscountPercent,
                        FinalCoins = x.Coins - (x.Coins * x.DiscountPercent / 100),

                        ImageUrl = x.ImageUrl,
                        Description = x.Description,

                        Badge = x.DiscountPercent > 0
                            ? $"{x.DiscountPercent}%"
                            : x.Rarity.Name.ToUpper()
                    })
                    .ToList();

                return ResponseData.GetSuccessResponse(data, "Outfits fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching outfits", ex.Message);
            }
        }

        public ResponseModel GetEmotes()
        {
            try
            {
                var data = _context.ShopItems
                    .AsNoTracking()
                    .Include(x => x.Category)
                    .Include(x => x.Rarity)
                    .Where(x => x.Category.Code == "emote")
                    .Select(x => new EmoteItemDto
                    {
                        Id = x.Id,
                        Slug = x.Slug,
                        Title = x.Title,

                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,

                        Price = x.Coins,
                        DiscountPercent = x.DiscountPercent,
                        FinalCoins = x.Coins - (x.Coins * x.DiscountPercent / 100),

                        ImageUrl = x.ImageUrl,
                        Description = x.Description,

                        Badge = x.DiscountPercent > 0
                            ? $"{x.DiscountPercent}%"
                            : x.Rarity.Name.ToUpper()
                    })
                    .ToList();

                return ResponseData.GetSuccessResponse(data, "Emotes fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching emotes", ex.Message);
            }
        }

        public ResponseModel GetItemBySlug(string slug)
        {
            try
            {
                var x = _context.ShopItems
                    .AsNoTracking()
                    .Include(i => i.Category)
                    .Include(i => i.Rarity)
                    .FirstOrDefault(i => i.Slug == slug);

                if (x == null)
                    return ResponseData.NotSuccessResponse("Item not found.");

                var finalCoins = x.Coins - (x.Coins * x.DiscountPercent / 100);
                var badge = x.DiscountPercent > 0 ? $"{x.DiscountPercent}%" : x.Rarity.Name.ToUpper();

                object dto = x.Category.Code switch
                {
                    "skin" => new SkinItemDto
                    {
                        Id = x.Id,
                        Slug = x.Slug,
                        Title = x.Title,
                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,
                        Price = x.Coins,
                        DiscountPercent = x.DiscountPercent,
                        FinalCoins = finalCoins,
                        ImageUrl = x.ImageUrl,
                        Description = x.Description,
                        Badge = badge
                    },
                    "outfit" => new OutfitItemDto
                    {
                        Id = x.Id,
                        Slug = x.Slug,
                        Title = x.Title,
                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,
                        Price = x.Coins,
                        DiscountPercent = x.DiscountPercent,
                        FinalCoins = finalCoins,
                        ImageUrl = x.ImageUrl,
                        Description = x.Description,
                        Badge = badge
                    },
                    "emote" => new EmoteItemDto
                    {
                        Id = x.Id,
                        Slug = x.Slug,
                        Title = x.Title,
                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,
                        Price = x.Coins,
                        DiscountPercent = x.DiscountPercent,
                        FinalCoins = finalCoins,
                        ImageUrl = x.ImageUrl,
                        Description = x.Description,
                        Badge = badge
                    },
                    _ => new
                    {
                        Id = x.Id,
                        x.Slug,
                        x.Title,
                        Category = x.Category.Code,
                        Rarity = x.Rarity.Name,
                        RarityCode = x.Rarity.Code,
                        PriceCoins = x.Coins,
                        x.DiscountPercent,
                        FinalCoins = finalCoins,
                        x.ImageUrl,
                        x.Description,
                        Badge = badge
                    }
                };

                return ResponseData.GetSuccessResponse(dto, "Item fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching item", ex.Message);
            }
        }
    }
}
