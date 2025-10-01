using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizCooldownDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IQuizCooldownService;
using GamePlanBackend.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace GamePlanBackend.Infrastructure.Services.QuizCooldownService
{
    public class QuizCooldownService : IQuizCooldownService
    {
        private readonly GamePlanBackendDbContext _context;

    
        private static readonly TimeSpan QuizCooldown = TimeSpan.FromDays(30);

        public QuizCooldownService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

     
        private static string ToHmsFromSeconds(int totalSeconds)
        {
            if (totalSeconds <= 0) return "00:00:00";
            var ts = TimeSpan.FromSeconds(totalSeconds);
            return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        private static string ToDdHhMmSs(TimeSpan span)
        {
            if (span < TimeSpan.Zero) span = TimeSpan.Zero;
            return $"{span.Days:D2}:{span.Hours:D2}:{span.Minutes:D2}:{span.Seconds:D2}";
        }


        public ResponseModel ActivateCooldown(StartCooldownDto dto)
        {
            try
            {
                if (dto == null || dto.UserId <= 0 || string.IsNullOrWhiteSpace(dto.QuizId))
                    return ResponseData.NotSuccessResponse("Invalid payload.");

                var slug = dto.QuizId.Trim();
                var userExists = _context.Tb_Users.AsNoTracking().Any(u => u.Id == dto.UserId);
                if (!userExists) return ResponseData.NotSuccessResponse("User not found.");

              
                var quiz = _context.Tb_Quizzes.AsNoTracking()
                             .FirstOrDefault(q => q.QuizId == slug);
                if (quiz == null) return ResponseData.NotSuccessResponse("Quiz not found.");

                var quizPk = quiz.Id;
                var now = DateTime.UtcNow;

                var rec = _context.Tb_QuizCooldowns
                          .FirstOrDefault(x => x.UserId == dto.UserId && x.QuizPk == quizPk);

               
                if (rec != null && rec.NextPlayableAtUtc > now)
                {
                    var remaining = rec.NextPlayableAtUtc - now;
                    return ResponseData.NotSuccessResponse(
                        $"Cooldown already active. Try again in {ToDdHhMmSs(remaining)}");
                }

                if (rec == null)
                {
                    rec = new Tb_QuizCooldown
                    {
                        UserId = dto.UserId,
                        QuizPk = quizPk,
                        LastPlayedAtUtc = now,
                        NextPlayableAtUtc = now.Add(QuizCooldown)
                    };
                    _context.Tb_QuizCooldowns.Add(rec);
                }
                else
                {
                    rec.LastPlayedAtUtc = now;
                    rec.NextPlayableAtUtc = now.Add(QuizCooldown);
                }

                _context.SaveChanges();

                var secs = (int)QuizCooldown.TotalSeconds;
                return ResponseData.GetSuccessResponse(new
                {
                    userId = dto.UserId,
                    quizId = slug,        
                    quizPk = quizPk,      
                    lastPlayedAtUtc = rec.LastPlayedAtUtc,
                    nextPlayableAtUtc = rec.NextPlayableAtUtc,
                    cooldownSeconds = secs,
                    cooldownTime = ToHmsFromSeconds(secs),
                    cooldownLabel = ToDdHhMmSs(TimeSpan.FromSeconds(secs))
                }, "Cooldown started for 30 days.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to activate cooldown", ex.Message);
            }
        }
    }

    
   
}
