using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.PaymentDtos;
using GamePlanBackend.Domain.Interference.IPaymentService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.PaymentService
{
    public class PaidItemsService : IPaidItemsService
    {
        private readonly GamePlanBackendDbContext _context;

        public PaidItemsService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel GetPaidItems(int userId)
        {
            try
            {
               
                var paidItems = _context.Tb_Payments
                    .Where(p => p.UserId == userId && p.Status.ToLower() == "paid")
                    .Select(p => new PaidItemDto
                    {
                        ChecklistName = p.ChecklistName,
                        ToolName = p.ProductName,
                        Price = p.Price,
                        CreatedAt = p.CreatedAt ?? DateTime.UtcNow
                    }).ToList();

              
                var distinctItems = paidItems
                    .GroupBy(p => new { p.ChecklistName, p.ToolName })
                    .Select(g => g.First())
                    .ToList();

                if (distinctItems.Count == 0)
                {
                    return ResponseData.ErrorResponse("No paid items found.");
                }

                return ResponseData.GetSuccessResponse(distinctItems, "Paid items fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching paid items: " + ex.Message);
            }
        }
    }
}
