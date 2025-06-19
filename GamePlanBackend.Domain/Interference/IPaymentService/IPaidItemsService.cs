using GamePlanBackend.Application.Common.ResponseType;

namespace GamePlanBackend.Domain.Interference.IPaymentService
{
    public interface IPaidItemsService
    {
        ResponseModel GetPaidItems(int userId);
    }

}
