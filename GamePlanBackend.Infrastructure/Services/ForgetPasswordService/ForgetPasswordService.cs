using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ForgetPasswordDto;
using GamePlanBackend.Domain.Interference.IEmailService;
using GamePlanBackend.Domain.Interference.IForgetPassword;
using GamePlanBackend.Infrastructure.Data;


namespace GamePlanBackend.Infrastructure.Services.ForgetPasswordService
{
    public class ForgetPasswordService : IForgetPassword
    {
        private readonly GamePlanBackendDbContext _context;
        private readonly IEmailService _emailService;

        public ForgetPasswordService(GamePlanBackendDbContext context, IEmailService emailService)
        {
            _context = context;
            _emailService = emailService;
        }

        public async Task<ResponseModel> RequestResetCodeAsync(RequestResetCodeDto request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Email == request.Email);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                var code = new Random().Next(100000, 999999).ToString();
                user.ResetCode = code;
                user.ResetCodeExpiry = DateTime.UtcNow.AddMinutes(10);
                _context.SaveChanges();

                string subject = "Reset Code";
                string body = $"Your reset code is: {code} (valid for 10 minutes)";
                var emailResult = await _emailService.SendEmailAsync(user.Email!, subject, body);

                if (!emailResult.Success)
                    return emailResult;

                return ResponseData.SaveResponse("Reset code sent to your email.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error sending reset code", ex.Message);
            }
        }

        public ResponseModel VerifyResetCode(VerifyResetCodeDto request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u =>
                    u.Email == request.Email &&
                    u.ResetCode == request.Code &&
                    u.ResetCodeExpiry > DateTime.UtcNow);

                if (user == null)
                    return ResponseData.NotSuccessResponse("Invalid or expired code.");

                return ResponseData.SaveResponse("Code verified. You can now reset your password.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error verifying code", ex.Message);
            }
        }

        public ResponseModel ResetPassword(ResetPasswordDto request)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u =>
                    u.Email == request.Email &&
                    u.ResetCode == request.Code &&
                    u.ResetCodeExpiry > DateTime.UtcNow);

                if (user == null)
                    return ResponseData.NotSuccessResponse("Invalid or expired code.");

                user.PasswordHash = request.NewPassword;
                user.ResetCode = null;
                user.ResetCodeExpiry = DateTime.MinValue;
                _context.SaveChanges();

                return ResponseData.SaveResponse("Password reset successful.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error resetting password", ex.Message);
            }
        }
    }

}
