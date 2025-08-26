using System.Data;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.PaymentDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IPaymentService;
using GamePlanBackend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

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
                    ProductName = paymentDto.ToolName,
                    Price = paymentDto.Price,
                    Status = paymentDto.Status,
                    CreatedAt = paymentDto.CreatedAt
                };

                _context.Tb_Payments.Add(payment);
                _context.SaveChanges();

                return ResponseData.SaveResponse("Payment saved successfully.");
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
                    ToolName = p.ProductName,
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


public async Task<ResponseModel> SavePaymentAndApplyRefill(HeartPaymentSaveDto dto)
    {
        try
        {
            var strategy = _context.Database.CreateExecutionStrategy();

            return await strategy.ExecuteAsync(async () =>
            {
                await using var tx = await _context.Database.BeginTransactionAsync(IsolationLevel.Serializable);

                var user = await _context.Tb_Users.FirstOrDefaultAsync(x => x.Id == dto.UserId);
                if (user == null)
                {
                    await tx.RollbackAsync();
                    return ResponseData.NotSuccessResponse("User not found");
                }

                const int DAILY_LIMIT = 3;
                const int MAX_HEARTS = 3;

                var nowUtc = DateTime.UtcNow;
                var startOfTodayUtc = nowUtc.Date;
                var endOfTodayUtc = startOfTodayUtc.AddDays(1);

             
                int paidBuysToday = await _context.Tb_Payments.CountAsync(p =>
                    p.UserId == dto.UserId &&
                    p.CreatedAt >= startOfTodayUtc &&
                    p.CreatedAt < endOfTodayUtc
                );

                if (paidBuysToday >= DAILY_LIMIT)
                {
                    await tx.RollbackAsync();
                    return ResponseData.NotSuccessResponse("Daily lives purchase limit reached (3/3). Try again after 24 hours UTC.");
                }

             
                var payment = new Tb_Payment
                {
                    UserId = dto.UserId,
                    ProductName = (dto.ProductName ?? string.Empty).Trim(), 
                    Price = dto.Price,
                    Status = string.IsNullOrWhiteSpace(dto.Status) ? "Paid" : dto.Status!.Trim(),
                    CreatedAt = nowUtc
                };
                _context.Tb_Payments.Add(payment);

               
                user.Hearts = MAX_HEARTS;
                user.LastLifeClaimed = nowUtc;

                await _context.SaveChangesAsync();
                await tx.CommitAsync();

                var nextRefill = user.Hearts >= MAX_HEARTS ? "00:00:00" : "03:00:00";

                return ResponseData.GetSuccessResponse(
                    new
                    {
                        Hearts = user.Hearts,
                        NextRefill = nextRefill,
                        PurchasesToday = paidBuysToday + 1,
                        DailyLimit = DAILY_LIMIT
                    },
                    "Payment saved & hearts updated"
                );
            });
        }
        catch (Exception ex)
        {
            return ResponseData.ErrorResponse("Error saving payment", ex.Message);
        }
    }


        private static bool IsDoubleXpActive(Tb_User u)
       => u.DoubleXpActiveUntil.HasValue && u.DoubleXpActiveUntil.Value > DateTime.UtcNow;

        private static void ActivateDoubleXpFor(Tb_User u, TimeSpan duration)
        {
            var now = DateTime.UtcNow;
            var baseTime = (u.DoubleXpActiveUntil.HasValue && u.DoubleXpActiveUntil.Value > now)
                ? u.DoubleXpActiveUntil.Value   // already active -> extend
                : now;                          // not active -> start now

            u.DoubleXpActiveUntil = baseTime.Add(duration);
        }
        private static string ToMinSec(int totalSeconds)
        {
            if (totalSeconds <= 0) return "00:00";
            var mins = totalSeconds / 60;
            var secs = totalSeconds % 60;
            return $"{mins:D2}:{secs:D2}";
        }


        public ResponseModel SaveDoubleXpPayment(DoubleXpPaymentSaveDto dto)
        {
            try
            {
                
                var user = _context.Tb_Users.FirstOrDefault(x => x.Id == dto.UserId);
                if (user == null) return ResponseData.NotSuccessResponse("User not found");

                if (dto.Price < 0) return ResponseData.NotSuccessResponse("Invalid price");

               
                var payment = new Tb_Payment
                {
                    UserId = dto.UserId,
                    ProductName = string.IsNullOrWhiteSpace(dto.ProductName) ? "Double XP (1h)" : dto.ProductName,
                    Price = dto.Price,
                    Status = dto.Status ?? "Paid",
                    CreatedAt = dto.CreatedAt ?? DateTime.UtcNow
                };
                _context.Tb_Payments.Add(payment);

               
                if (!string.Equals(payment.Status, "Paid", StringComparison.OrdinalIgnoreCase))
                {
                    _context.SaveChanges();
                    return ResponseData.NotSuccessResponse("Payment not confirmed");
                }

                // Activate/extend Double XP for 1 hour
                ActivateDoubleXpFor(user, TimeSpan.FromHours(1));

                _context.SaveChanges();

                int secondsRemaining = user.DoubleXpActiveUntil.HasValue
     ? (int)Math.Max(0, (user.DoubleXpActiveUntil.Value - DateTime.UtcNow).TotalSeconds)
     : 0;


                string minatremain = ToMinSec(secondsRemaining);


                return ResponseData.GetSuccessResponse(new
                {
                    active = true,
                    activeUntilUtc = user.DoubleXpActiveUntil,
                    minatremain = minatremain
                }, "Payment saved & Double XP activated for 1 hour");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error saving Double XP payment", ex.Message);
            }
        }



        public ResponseModel ActivateQuizFrenzy(QuizFrenzyPaymentSaveDto dto, int durationMinutes = 30)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
                if (user == null) return ResponseData.NotSuccessResponse("User not found");

                // Add payment record
                _context.Tb_Payments.Add(new Tb_Payment
                {
                    UserId = dto.UserId,
                    Email = user.Email ?? string.Empty,
                    ProductName = dto.ProductName,
                    Price = dto.Price,
                    Status = dto.Status ?? "Paid",
                    CreatedAt = dto.CreatedAt ?? DateTime.UtcNow
                });

                var now = DateTime.UtcNow;
                user.UnlimitedLivesUntil = now.AddMinutes(durationMinutes);  // Set expiration to 30 minutes later
                _context.SaveChanges();

                // Return success response with expiration details
                var expiresAt = user.UnlimitedLivesUntil.Value;
                return ResponseData.GetSuccessResponse(new
                {
                    allowed = true,
                    boost = "UnlimitedLives",
                    expiresAt = expiresAt,
                    remainingSeconds = (int)(expiresAt - now).TotalSeconds
                }, "Quiz Frenzy activated");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error activating Quiz Frenzy", ex.Message);
            }
        }



        public ResponseModel GetQuizFrenzyStatus(int userId)
        {
            var user = _context.Tb_Users.FirstOrDefault(u => u.Id == userId);
            if (user == null)
                return ResponseData.NotSuccessResponse("User not found");

            var now = DateTime.UtcNow;
            var isActive = user.UnlimitedLivesUntil.HasValue && user.UnlimitedLivesUntil > now;
            var expiresAt = isActive ? user.UnlimitedLivesUntil.Value : (DateTime?)null;

            return ResponseData.GetSuccessResponse(new
            {
                allowed = isActive,
                boost = "UnlimitedLives",
                expiresAt = expiresAt,
                remainingSeconds = isActive ? (int)(expiresAt.Value - now).TotalSeconds : 0
            }, isActive ? "Quiz Frenzy active" : "Quiz Frenzy inactive");
        }




    }



}



