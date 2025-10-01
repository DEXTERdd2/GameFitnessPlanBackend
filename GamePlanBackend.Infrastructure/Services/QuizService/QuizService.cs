using System.Security.Claims;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizCooldownDtos;
using GamePlanBackend.Application.DTOs.QuizDtos;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IQuizService;
using GamePlanBackend.Infrastructure.Data;
using GamePlanBackend.Infrastructure.Utils;
using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json;

namespace GamePlanBackend.Infrastructure.Services.QuizService
{
    public class QuizService : IQuizService
    {
        private readonly GamePlanBackendDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private static readonly TimeSpan QuizCooldown = TimeSpan.FromDays(30);

        public QuizService(GamePlanBackendDbContext context, IHttpContextAccessor httpContextAccessor)
        {
            _context = context;
            _httpContextAccessor = httpContextAccessor;
        }

        public ResponseModel AddQuiz(QuizDto dto)
        {
            try
            {
                var quiz = new Tb_Quiz
                {
                    QuizId = dto.QuizId,
                    QuizTitle = dto.QuizTitle,
                    Description = dto.Description,
                    QuizType = dto.QuizType,
                    Icon = dto.Icon,
                    Dimensions = dto.Dimensions == null ? null : JsonConvert.SerializeObject(dto.Dimensions),
                    Archetypes = dto.Archetypes == null ? null : JsonConvert.SerializeObject(dto.Archetypes),
                    AnswerOptions = dto.AnswerOptions == null ? null : JsonConvert.SerializeObject(dto.AnswerOptions),
                    AnswerValues = dto.AnswerValues == null ? null : JsonConvert.SerializeObject(dto.AnswerValues),
                    Questions = dto.Questions == null ? null : JsonConvert.SerializeObject(dto.Questions),
                    ScoringLogic = dto.ScoringLogic == null ? null : JsonConvert.SerializeObject(dto.ScoringLogic),
                    //UserId = dto.UserId
                };


                _context.Tb_Quizzes.Add(quiz);
                _context.SaveChanges();

                return ResponseData.SaveResponse("Quiz added successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to add quiz", ex.Message);
            }
        }

        public ResponseModel GetAllQuizzes(string? quizId = null)
        {
            try
            {
                var query = _context.Tb_Quizzes.AsNoTracking().AsQueryable();

                if (!string.IsNullOrWhiteSpace(quizId))
                    query = query.Where(x => x.QuizId == quizId);

                var quizzes = new List<QuizDto>();
                foreach (var q in query.AsEnumerable())
                {
                    var dimensions = JsonParseHelpers.TryParseDimensions(q.Dimensions);
                    var archetypes = JsonParseHelpers.TryParseStringList(q.Archetypes, "label", "text", "name", "title", "value");
                    var answerOptions = JsonParseHelpers.TryParseStringList(q.AnswerOptions, "label", "text", "name", "title", "value");
                    var answerValues = JsonParseHelpers.TryParseIntList(q.AnswerValues);
                    var questions = JsonParseHelpers.TryParse<List<QuestionDto>>(q.Questions);
                    var scoringLogic = JsonParseHelpers.TryParse<ScoringLogicDto>(q.ScoringLogic);

                    quizzes.Add(new QuizDto
                    {
                        Id = q.Id,
                        QuizId = q.QuizId ?? string.Empty,
                        QuizTitle = q.QuizTitle,
                        Description = q.Description,
                        Icon = q.Icon,
                        QuizType = q.QuizType,
                        Dimensions = dimensions,
                        Archetypes = archetypes,
                        AnswerOptions = answerOptions,
                        AnswerValues = answerValues,
                        Questions = questions,
                        ScoringLogic = scoringLogic
                    });
                }

                var msg = string.IsNullOrWhiteSpace(quizId)
                    ? "All quizzes fetched."
                    : (quizzes.Count > 0 ? "Quiz fetched." : $"No quiz found for quizId '{quizId}'.");

                return ResponseData.GetSuccessResponse(quizzes, msg);
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching quizzes", ex.Message);
            }
        }


        private static string ToHms(int secs)
        {
            if (secs <= 0) return "00:00:00";
            var ts = TimeSpan.FromSeconds(secs);
            return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        }

        public ResponseModel GetQuizzesMeta(int? userId = null, string category = "")
        {
            try
            {
                if (userId == null)
                {
                    var userIdClaim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                    if (userIdClaim == null)
                        return ResponseData.ErrorResponse("User not authenticated", "User authentication failed.");

                    userId = int.Parse(userIdClaim);
                }

                IQueryable<Tb_Quiz> query = _context.Tb_Quizzes;

                if (category == "MyQuizzes")
                {
                    query = query.Where(q => _context.Tb_BuyQuizzes
                                             .Any(bq => bq.UserId == userId && bq.QuizId == q.Id));
                }
                else if (category == "PaidQuizzes")
                {
                    query = query.Where(q =>
                        q.IsPaidQuiz == true &&
                        q.IsRecommended == false &&
                        q.IsFreeQuiz == false &&
                        !_context.Tb_BuyQuizzes.Any(bq => bq.UserId == userId && bq.QuizId == q.Id) &&
                        !string.IsNullOrEmpty(q.Price) &&
                        !string.IsNullOrEmpty(q.Tag));
                }
                else if (category == "RecommendedQuizzes")
                {
                    query = query.Where(q =>
                        q.IsRecommended == true &&
                        !_context.Tb_BuyQuizzes.Any(bq => bq.UserId == userId && bq.QuizId == q.Id));
                }
                else if (category == "FreeQuizzes")
                {
                    query = query.Where(q => q.IsFreeQuiz == true);
                }
                else
                {
                    return ResponseData.ErrorResponse("Invalid category", "Category not recognized.");
                }

                var quizzes = query.AsNoTracking().ToList();
                var now = DateTime.UtcNow;

                // 🔑 Prefetch per-user cooldowns mapped by QuizPk (q.Id)
                var quizIds = quizzes.Select(q => q.Id).ToList();
                var cooldowns = _context.Tb_QuizCooldowns.AsNoTracking()
                    .Where(c => c.UserId == userId && quizIds.Contains(c.QuizPk))
                    .ToDictionary(c => c.QuizPk, c => c);

                object resultDtoList;

                switch (category)
                {
                    case "MyQuizzes":
                        resultDtoList = quizzes.Select(q =>
                        {
                            cooldowns.TryGetValue(q.Id, out var cd);
                            bool canPlay = cd == null || cd.NextPlayableAtUtc <= now;
                            int secondsRemaining = canPlay ? 0 : (int)Math.Ceiling((cd!.NextPlayableAtUtc - now).TotalSeconds);

                            return new
                            {
                                quizId = q.QuizId ?? "",
                                slug = q.QuizId ?? "",
                                imgSrc = q.Icon ?? "",
                                title = q.QuizTitle,
                                description = q.Description ?? "",
                                progress = q.Progress ?? 0,
                                color = q.Color ?? "",
                                noq = q.NOQ ?? 0,
                                heartCost = q.HeartCost,

                                // ⏱ per-user cooldown
                                canPlay,
                                secondsRemaining,
                                timeRemaining = ToHms(secondsRemaining),
                                lastPlayedAtUtc = cd?.LastPlayedAtUtc,
                                nextPlayableAtUtc = cd?.NextPlayableAtUtc
                            };
                        }).ToList();
                        break;

                    case "PaidQuizzes":
                        resultDtoList = quizzes.Select(q => new
                        {
                            quizId = q.QuizId ?? "",
                            imgSrc = q.Icon ?? "",
                            title = q.QuizTitle,
                            description = q.Description ?? "",
                            price = q.Price ?? "",
                            tag = q.Tag,
                            color = q.Color ?? ""
                        }).ToList();
                        break;

                    case "RecommendedQuizzes":
                        resultDtoList = quizzes.Select(q => new
                        {
                            quizId = q.QuizId ?? "",
                            imgSrc = q.Icon ?? "",
                            title = q.QuizTitle,
                            price = q.Price ?? "",
                            locked = q.Locked,
                            points = q.Tag ?? "",
                            color = q.Color ?? "",
                            buttonColor = "bg-blue-600 hover:bg-blue-700",
                            textColor = "text-blue-600"
                        }).ToList();
                        break;

                    case "FreeQuizzes":
                        resultDtoList = quizzes.Select(q =>
                        {
                            cooldowns.TryGetValue(q.Id, out var cd);
                            bool canPlay = cd == null || cd.NextPlayableAtUtc <= now;
                            int secondsRemaining = canPlay ? 0 : (int)Math.Ceiling((cd!.NextPlayableAtUtc - now).TotalSeconds);

                            return new
                            {
                                quizId = q.QuizId ?? "",
                                slug = q.QuizId ?? "",
                                imgSrc = q.Icon ?? "",
                                title = q.QuizTitle,
                                hearts = q.HeartCost,
                                description = q.Description ?? "",
                                color = q.Color ?? "",
                                noq = q.NOQ ?? 0,

                                // ⏱ per-user cooldown
                                canPlay,
                                secondsRemaining,
                                timeRemaining = ToHms(secondsRemaining),
                                lastPlayedAtUtc = cd?.LastPlayedAtUtc,
                                nextPlayableAtUtc = cd?.NextPlayableAtUtc
                            };
                        }).ToList();
                        break;

                    default:
                        return ResponseData.ErrorResponse("Invalid category", "Category not recognized.");
                }

                return ResponseData.GetSuccessResponse(resultDtoList, "Quizzes meta data fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch quiz metas", ex.Message);
            }
        }




        public ResponseModel GetQuizQuestionsById(string quizId)
        {
            try
            {
                var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == quizId);
                if (quiz == null)
                    return ResponseData.ErrorResponse("Quiz not found");

                var dto = new QuizMetaDto
                {
                    Id = quiz.Id.ToString(),
                    quizId = quiz.QuizId ?? string.Empty,
                    Title = quiz.QuizTitle,
                    Description = quiz.Description ?? string.Empty,
                    Icon = quiz.Icon ?? string.Empty,
                    Questions = string.IsNullOrEmpty(quiz.Questions)
                        ? new List<QuestionDto>()
                        : JsonConvert.DeserializeObject<List<QuestionDto>>(quiz.Questions) ?? new List<QuestionDto>()
                };

                return ResponseData.GetSuccessResponse(dto, "Quiz meta with questions fetched");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch quiz meta with questions", ex.Message);
            }
        }


        public ResponseModel BuyQuiz(BuyQuizByPoints dto)
        {
            try
            {

                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found");


                var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == dto.QuizId);
                if (quiz == null)
                    return ResponseData.NotSuccessResponse("Quiz not found");


                var alreadyPurchased = _context.Tb_BuyQuizzes
                    .Any(x => x.UserId == dto.UserId && x.QuizId == quiz.Id);
                if (alreadyPurchased)
                    return ResponseData.NotSuccessResponse("Quiz already purchased");


                if (user.Points < dto.QuizPrice)
                    return ResponseData.NotSuccessResponse("Not enough points");


                user.Points -= dto.QuizPrice;


                _context.Tb_BuyQuizzes.Add(new Tb_BuyQuiz
                {
                    UserId = dto.UserId,
                    QuizId = quiz.Id,
                    IsCompleted = false,
                    PurchasedAt = DateTime.UtcNow
                });


                _context.SaveChanges();


                return ResponseData.GetSuccessResponse(new
                {
                    RemainingPoints = user.Points
                }, "Quiz purchased successfully");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error purchasing quiz", ex.Message);
            }
        }

        public ResponseModel BuyQuizbystripe(BuyQuizByStripeDto dto)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found");

                var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == dto.QuizId);
                if (quiz == null)
                    return ResponseData.NotSuccessResponse("Quiz not found");

                var alreadyPurchased = _context.Tb_BuyQuizzes
                    .Any(x => x.UserId == dto.UserId && x.QuizId == quiz.Id);

                if (alreadyPurchased)
                    return ResponseData.NotSuccessResponse("Quiz already purchased");

                _context.Tb_BuyQuizzes.Add(new Tb_BuyQuiz
                {
                    UserId = dto.UserId,
                    QuizId = quiz.Id,
                    IsCompleted = true,
                    Status = "Paid",
                    PurchasedAt = DateTime.UtcNow
                });

                _context.SaveChanges();

                return ResponseData.GetSuccessResponse(new
                {
                    PurchasedQuizId = quiz.Id,
                    Status = "Paid"
                }, "Quiz purchased successfully via Stripe.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error purchasing quiz", ex.Message);
            }
        }

        private static bool IsDoubleXpActive(Tb_User u)
    => u.DoubleXpActiveUntil.HasValue && u.DoubleXpActiveUntil.Value > DateTime.UtcNow;

        private static string ToMinSec(int totalSeconds)
        {
            if (totalSeconds <= 0) return "00:00";
            var m = totalSeconds / 60;
            var s = totalSeconds % 60;
            return $"{m:D2}:{s:D2}";
        }
        public ResponseModel ResultQuizPoints(ResultQuizPointsDto dto)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
                if (user == null) return ResponseData.NotSuccessResponse("User not found");

                var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == dto.QuizId);
                if (quiz == null) return ResponseData.NotSuccessResponse("Quiz not found");

                var basePoints = dto.PointsToAdd;

                var isDoubleXp = user.DoubleXpActiveUntil.HasValue && user.DoubleXpActiveUntil.Value > DateTime.UtcNow;
                var multiplier = isDoubleXp ? 2 : 1;
                var awarded = basePoints * multiplier;

                user.Points += awarded;
                _context.SaveChanges();

                // optional countdown for UI
                int secondsRemaining = user.DoubleXpActiveUntil.HasValue
                    ? (int)Math.Max(0, (user.DoubleXpActiveUntil.Value - DateTime.UtcNow).TotalSeconds)
                    : 0;
                string minatremain = $"{secondsRemaining / 60:D2}:{secondsRemaining % 60:D2}";

                // ✅ message depends on Double XP status
                var successMessage = isDoubleXp
                    ? $"Points added (Double XP): {basePoints} × 2 = {awarded}"
                    : $"Points added successfully: {awarded}";

                return ResponseData.GetSuccessResponse(new
                {
                    basePoints,
                    appliedMultiplier = multiplier,
                    pointsAwarded = awarded,
                    updatedPoints = user.Points,
                    isDoubleXp,
                    doubleXpActiveUntilUtc = user.DoubleXpActiveUntil,
                    minatremain
                }, successMessage);
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error rewarding points", ex.Message);
            }
        }



       
        //private static string ToHmsFromSeconds(int totalSeconds)
        //{
        //    if (totalSeconds <= 0) return "00:00:00";
        //    var ts = TimeSpan.FromSeconds(totalSeconds);
        //    return $"{(int)ts.TotalHours:D2}:{ts.Minutes:D2}:{ts.Seconds:D2}";
        //}
        //private static string ToDdHhMmSs(TimeSpan span)
        //{
        //    if (span < TimeSpan.Zero) span = TimeSpan.Zero;
        //    return $"{span.Days:D2}:{span.Hours:D2}:{span.Minutes:D2}:{span.Seconds:D2}";
        //}

        //public ResponseModel ActivateCooldown(StartCooldownDto dto)
        //{
        //    try
        //    {
        //        if (dto == null || string.IsNullOrWhiteSpace(dto.QuizId))
        //            return ResponseData.NotSuccessResponse("Invalid payload.");

        //        var slug = dto.QuizId.Trim();
        //        var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == slug);
        //        if (quiz == null)
        //            return ResponseData.NotSuccessResponse("Quiz not found.");

        //        var now = DateTime.UtcNow;


        //        if (quiz.NextPlayableAtUtc.HasValue && quiz.NextPlayableAtUtc.Value > now)
        //        {
        //            var remaining = quiz.NextPlayableAtUtc.Value - now;
        //            return ResponseData.NotSuccessResponse(
        //                $"Cooldown already active. Try again in {ToDdHhMmSs(remaining)}");
        //        }


        //        quiz.LastPlayedAtUtc = now;
        //        quiz.NextPlayableAtUtc = now.Add(QuizCooldown);
        //        _context.SaveChanges();

        //        var cooldownSeconds = (int)QuizCooldown.TotalSeconds;

        //        return ResponseData.GetSuccessResponse(new
        //        {
        //            userId = dto.UserId,
        //            quizId = slug,
        //            lastPlayedAtUtc = quiz.LastPlayedAtUtc,
        //            nextPlayableAtUtc = quiz.NextPlayableAtUtc,
        //            cooldownSeconds,
        //            cooldownTime = ToHmsFromSeconds(cooldownSeconds),
        //            cooldownLabel = ToDdHhMmSs(TimeSpan.FromSeconds(cooldownSeconds))
        //        }, "Cooldown started for 30 days.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return ResponseData.ErrorResponse("Failed to activate cooldown", ex.Message);
        //    }
        //}
       

        //public ResponseModel ResultQuizPoints(ResultQuizPointsDto dto)
        //{
        //    try
        //    {

        //        var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
        //        if (user == null)
        //            return ResponseData.NotSuccessResponse("User not found");


        //        var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == dto.QuizId);
        //        if (quiz == null)
        //            return ResponseData.NotSuccessResponse("Quiz not found");


        //        //var alreadyPurchased = _context.Tb_BuyQuizzes
        //        //    .Any(x => x.UserId == dto.UserId && x.QuizId == quiz.Id);
        //        //if (!alreadyPurchased)
        //        //    return ResponseData.NotSuccessResponse("Quiz not owned");


        //        user.Points += dto.PointsToAdd;

        //        _context.SaveChanges();


        //        return ResponseData.GetSuccessResponse(new
        //        {
        //            UpdatedPoints = user.Points
        //        }, "Points added successfully");
        //    }
        //    catch (Exception ex)
        //    {
        //        return ResponseData.ErrorResponse("Error rewarding points", ex.Message);
        //    }
        //}






    }
}
