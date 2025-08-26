
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.PaymentDtos;

namespace GamePlanBackend.Domain.Interference.IPaymentService
{
    public interface IPaymentService
    {
        ResponseModel SavePayment(PaymentDto paymentDto);
        ResponseModel GetAllPayments();
        Task<ResponseModel> SavePaymentAndApplyRefill(HeartPaymentSaveDto dto);
        ResponseModel SaveDoubleXpPayment(DoubleXpPaymentSaveDto dto);
        ResponseModel ActivateQuizFrenzy(QuizFrenzyPaymentSaveDto dto, int durationMinutes = 30);
        ResponseModel GetQuizFrenzyStatus(int userId);
    }

}
