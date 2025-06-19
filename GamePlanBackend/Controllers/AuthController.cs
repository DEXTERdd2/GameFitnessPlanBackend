using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.DTOs.AuthDtos;
using GamePlanBackend.Domain.Interference.IAuthService;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;

        public AuthController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpPost("register")]
        public IActionResult Register([FromForm] RegisterRequest request)
        {
            try
            {
                var result = _authService.Register(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var error = ResponseData.ErrorResponse("Registration failed", ex.Message);
                return StatusCode(error.statusCode, error);
            }
        }


        [HttpPost("oauth-login")]
        public IActionResult OAuthLogin([FromForm] OAuthLoginRequest request)
        {
            try
            {
                var result = _authService.OAuthLogin(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var error = ResponseData.ErrorResponse("OAuth login failed", ex.Message);
                return StatusCode(error.statusCode, error);
            }
        }

        [HttpPost("update-profile")]
        public IActionResult UpdateProfile([FromForm] UpdateProfileRequest request)
        {
            try
            {
                var result = _authService.UpdateUserProfile(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var error = ResponseData.ErrorResponse("Profile update failed", ex.Message);
                return StatusCode(error.statusCode, error);
            }
        }




        [HttpPost("login")]
        public IActionResult Login([FromForm] LoginRequest request)
        {
            try
            {
                var result = _authService.Login(request);
                return StatusCode(result.statusCode, result);
            }
            catch (Exception ex)
            {
                var error = ResponseData.ErrorResponse("Login failed", ex.Message);
                return StatusCode(error.statusCode, error);
            }
        }
    }

}
