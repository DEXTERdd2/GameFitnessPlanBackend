using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ForgetPasswordDto;

namespace GamePlanBackend.Domain.Interference.IForgetPassword
{
   public interface IForgetPassword
    {
        ResponseModel RequestResetCode(RequestResetCodeDto request);
        ResponseModel VerifyResetCode(VerifyResetCodeDto request);
        ResponseModel ResetPassword(ResetPasswordDto request);
    }
}
