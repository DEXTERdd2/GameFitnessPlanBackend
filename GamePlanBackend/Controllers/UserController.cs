using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.DTOs.Tb_UserDto;
using GamePlanBackend.Application.DTOs.Tb_UserDtos;
using GamePlanBackend.Domain.Interference.IUserService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UserController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        public IActionResult GetAll()
        {
            try
            {
                var result = _userService.GetAll();
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Error fetching users", ex.Message));
            }
        }

        [HttpGet("{id}")]
        public IActionResult GetById(int id)
        {
            try
            {
                var result = _userService.GetById(id);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Error fetching user", ex.Message));
            }
        }

        [HttpPut("update-account")]
        public IActionResult UpdateAccount([FromForm] UpdateAccountRequest request)
        {
            try
            {
                var result = _userService.Update(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Error updating user", ex.Message));
            }
        }

        [HttpGet("get-profile/{id}")]
        public IActionResult GetProfile(int id)
        {
            try
            {
                var result = _userService.GetProfile(id);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Unexpected error fetching profile", ex.Message));
            }
        }

        [HttpPut("update-profile")]
        public IActionResult UpdateProfile([FromBody] UpdateUserProfileRequest request)
        {
            try
            {
                var result = _userService.UpdateProfile(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Unexpected error updating profile", ex.Message));
            }
        }

        [HttpGet("assets/{userId}")]
        public IActionResult GetUserAssets(int userId)
        {
            try
            {
                var result = _userService.GetUserAssets(userId);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Error fetching user assets", ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public IActionResult Delete(int id)
        {
            try
            {
                var result = _userService.Delete(id);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ResponseData.ErrorResponse("Error deleting user", ex.Message));
            }
        }
    }

}