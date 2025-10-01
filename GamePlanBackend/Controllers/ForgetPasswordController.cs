using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ForgetPasswordDto;
using GamePlanBackend.Domain.Interference.IForgetPassword;
using Microsoft.AspNetCore.Mvc;

namespace GamePlanBackend.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ForgetPasswordController : ControllerBase
    {
        private readonly IForgetPassword _forgetPasswordService;

        public ForgetPasswordController(IForgetPassword forgetPasswordService)
        {
            _forgetPasswordService = forgetPasswordService;
        }

        [HttpPost("request-reset-code")]
        public async Task<IActionResult> RequestResetCode([FromForm] RequestResetCodeDto request)
        {
            try
            {
                var response = await _forgetPasswordService.RequestResetCodeAsync(request);
                return StatusCode(response.statusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }

        [HttpPost("verify-reset-code")]
        public IActionResult VerifyResetCode([FromForm] VerifyResetCodeDto request)
        {
            try
            {
                var response = _forgetPasswordService.VerifyResetCode(request);
                return StatusCode(response.statusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }



        [HttpPost("reset-password")]
        public IActionResult ResetPassword([FromForm] ResetPasswordDto request)
        {
            try
            {
                var response = _forgetPasswordService.ResetPassword(request);
                return StatusCode(response.statusCode, response);
            }
            catch (Exception ex)
            {
                var errorResponse = new ResponseModel
                {
                    statusCode = 500,
                    Message = "Error" + ex.Message
                };
                return StatusCode(500, errorResponse);
            }
        }
    }
}
