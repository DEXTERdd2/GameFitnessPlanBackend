using GamePlanBackend.Application.Common.ResponseType;

namespace GamePlanBackend.Domain.Interference.IEmailService
{
    public interface IEmailService
    {
        Task<ResponseModel> SendEmailAsync(string to, string subject, string htmlBody);
    }
}
