using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.AuthDtos;
using GamePlanBackend.Domain.Interference.IAuthService;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
  
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IConfiguration _config;

        public AuthController(IAuthService authService, IConfiguration config)
        {
            _authService = authService;
            _config = config;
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
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Registration failed: " + ex.Message
                };
                return StatusCode(500, errorResponse); 
            }
        }

        [HttpGet("verify-email")]
        public IActionResult VerifyEmail([FromQuery] int userId, [FromQuery] string token, [FromQuery] bool redirect = true)
        {
            try
            {
                var res = _authService.VerifyEmail(userId, token);
                if (res.IsError) return BadRequest(res);

                // Swagger-friendly path
                if (!redirect) return Ok(res);

                var loginUrl = _config["App:LoginRedirect"] ?? "https://your-frontend.com/login?verified=1";
                return Redirect(loginUrl);
            }
            catch (Exception ex)
            {
                
                return StatusCode(500, new ResponseModel
                {
                    statusCode = 500,
                    Message = "Email verification failed: " + ex.Message
                });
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
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Login failed: " + ex.Message
                };
                return StatusCode(500, errorResponse);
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
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "OAuth login failed: " + ex.Message
                };
                return StatusCode(500, errorResponse);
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
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Profile update failed: " + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }


      



    }
}
