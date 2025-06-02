
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.PaymentDtos;

namespace GamePlanBackend.Domain.Interference.IPaymentService
{
    public interface IPaymentService
    {
        ResponseModel SavePayment(PaymentDto paymentDto);
        ResponseModel GetAllPayments();
    }

}
