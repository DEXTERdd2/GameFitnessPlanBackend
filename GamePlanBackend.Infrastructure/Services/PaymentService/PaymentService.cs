using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.PaymentDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IPaymentService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.PaymentService
{
    public class PaymentService : IPaymentService
    {
        private readonly GamePlanBackendDbContext _context;

        public PaymentService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel SavePayment(PaymentDto paymentDto)
        {
            try
            {
                var payment = new Tb_Payment
                {
                    UserId = paymentDto.UserId,
                    Email = paymentDto.Email,
                    ChecklistName = paymentDto.ChecklistName,
                    ToolName = paymentDto.ToolName,
                    Price = paymentDto.Price,
                    Status = paymentDto.Status,
                    CreatedAt = paymentDto.CreatedAt
                };

                _context.Tb_Payments.Add(payment);
                _context.SaveChanges();

                return ResponseData.SaveResponse( "Payment saved successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse(ex.Message, "Failed to save payment");
            }
        }

       

        public ResponseModel GetAllPayments()
        {
            try
            {
                var payments = _context.Tb_Payments.ToList();

                var dtos = payments.Select(p => new PaymentDto
                {
                    UserId = p.UserId,
                    Email = p.Email,
                    ChecklistName = p.ChecklistName,
                    ToolName = p.ToolName,
                    Price = p.Price,
                    Status = p.Status,
                    CreatedAt = p.CreatedAt
                }).ToList();

                return ResponseData.SaveResponse(dtos, "All payments fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse(ex.Message, "Failed to fetch payments");
            }
        }
    }

}
