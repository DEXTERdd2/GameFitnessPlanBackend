using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Domain.Interference.IShopItemService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.API.Controllers
{
    [ApiController]
    [Route("api/shop")]
    public class ShopController : ControllerBase
    {
        private readonly IShopItemService _svc;
        public ShopController(IShopItemService svc) => _svc = svc;

        [HttpGet("skins")]
        public IActionResult GetSkins()
        {
            try
            {
           
            var result = _svc.GetSkins();
            return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("outfits")]
        public IActionResult GetOutfits()
        {
            try { 
            var result = _svc.GetOutfits();
            return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("emotes")]
        public IActionResult GetEmotes()
        {
            try { 
            var result = _svc.GetEmotes();
            return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpGet("items/{slug}")]
        public IActionResult GetBySlug(string slug)
        {
            try { 
            var result = _svc.GetItemBySlug(slug);
            return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    IsError = true,
                    ResponseMessage = "Internal server error: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }
    }
}

