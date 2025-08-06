using System.Drawing;
using System.Security.Claims;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizDtos;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IQuizService;
using GamePlanBackend.Infrastructure.Data;
using Microsoft.AspNetCore.Http;
using Newtonsoft.Json;

namespace GamePlanBackend.Infrastructure.Services.QuizService
{
    public class QuizService : IQuizService
    {
        private readonly GamePlanBackendDbContext _context;
        private readonly IHttpContextAccessor _httpContextAccessor;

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
                    QuizId=dto.QuizId,
                    QuizTitle = dto.QuizTitle,
                    Description = dto.Description,
                    Icon = dto.Icon,
                    Dimensions = dto.Dimensions == null ? null : JsonConvert.SerializeObject(dto.Dimensions),
                    Archetypes = dto.Archetypes == null ? null : JsonConvert.SerializeObject(dto.Archetypes),
                    AnswerOptions = dto.AnswerOptions == null ? null : JsonConvert.SerializeObject(dto.AnswerOptions),
                    AnswerValues = dto.AnswerValues == null ? null : JsonConvert.SerializeObject(dto.AnswerValues),
                    Questions = dto.Questions == null ? null : JsonConvert.SerializeObject(dto.Questions),
                    ScoringLogic = dto.ScoringLogic == null ? null : JsonConvert.SerializeObject(dto.ScoringLogic),
                    UserId = dto.UserId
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

        public ResponseModel GetAllQuizzes()
        {
            try
            {
                var quizzes = _context.Tb_Quizzes.Select(q => new QuizDto
                {
                    Id = q.Id,
                    QuizId = q.QuizId ?? string.Empty,
                    QuizTitle = q.QuizTitle,
                    Description = q.Description,
                    Icon = q.Icon,
                    Dimensions = string.IsNullOrEmpty(q.Dimensions) ? null : JsonConvert.DeserializeObject<List<string>>(q.Dimensions),
                    Archetypes = string.IsNullOrEmpty(q.Archetypes) ? null : JsonConvert.DeserializeObject<List<string>>(q.Archetypes),
                    AnswerOptions = string.IsNullOrEmpty(q.AnswerOptions) ? null : JsonConvert.DeserializeObject<List<string>>(q.AnswerOptions),
                    AnswerValues = string.IsNullOrEmpty(q.AnswerValues) ? null : JsonConvert.DeserializeObject<List<int>>(q.AnswerValues),
                    Questions = string.IsNullOrEmpty(q.Questions) ? null : JsonConvert.DeserializeObject<List<QuestionDto>>(q.Questions),
                    ScoringLogic = string.IsNullOrEmpty(q.ScoringLogic) ? null : JsonConvert.DeserializeObject<ScoringLogicDto>(q.ScoringLogic),
                    UserId = q.UserId
                }).ToList();


                return ResponseData.GetSuccessResponse(quizzes, "All quizzes fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching quizzes", ex.Message);
            }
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
                        q.HeartCost == 0 &&
                        q.IsRecommended == false &&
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
                    query = query.Where(q => q.HeartCost > 0);
                }
                else
                {
                    return ResponseData.ErrorResponse("Invalid category", "Category not recognized.");
                }

                var quizzes = query.ToList();
                object resultDtoList;

            
                switch (category)
                {
                    case "MyQuizzes":
                        resultDtoList = quizzes.Select(q => new
                        {
                            id = q.QuizId ?? "",
                            slug = q.QuizId ?? "",
                            imgSrc = q.Icon ?? "",
                            title = q.QuizTitle,
                            description = q.Description ?? "",
                            progress = q.Progress ?? 0,
                            color = q.Color ?? "",
                            noq= q.NOQ ?? 0
                        }).ToList();
                        break;

                    case "PaidQuizzes":
                        resultDtoList = quizzes.Select(q => new
                        {
                            id = q.QuizId ?? "",
                            imgSrc = q.Icon ?? "",
                            title = q.QuizTitle,
                            description = q.Description ?? "",
                            price = q.Price ?? "",
                            tag = q.Tag ,
                            color = q.Color ?? ""
                        }).ToList();
                        break;

                    case "RecommendedQuizzes":
                        resultDtoList = quizzes.Select(q => new
                        {
                            id = q.QuizId ?? "",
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
                        resultDtoList = quizzes.Select(q => new
                        {
                            id = q.QuizId ?? "",
                            slug = q.QuizId ?? "",
                            imgSrc = q.Icon ?? "",
                            title = q.QuizTitle,
                            hearts = q.HeartCost,
                            description = q.Description ?? "",
                            color = q.Color ?? ""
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







        //public ResponseModel GetQuizzesMeta(int? userId = null, string category = "")
        //{
        //    try
        //    {
        //        bool IsRecommended = false;
        //        if (userId == null)
        //        {
        //            var userIdClaim = _httpContextAccessor.HttpContext.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        //            if (userIdClaim == null)
        //            {
        //                return ResponseData.ErrorResponse("User not authenticated", "User authentication failed.");
        //            }
        //            userId = int.Parse(userIdClaim);
        //        }

        //        IQueryable<Tb_Quiz> query = _context.Tb_Quizzes;


        //        if (category == "MyQuizzes")
        //        {

        //            query = query.Where(q => _context.Tb_BuyQuizzes
        //                                         .Any(bq => bq.UserId == userId && bq.QuizId == q.Id));
        //        }
        //        else if (category == "PaidQuizzes")
        //        {

        //            query = query.Where(q => q.HeartCost == 0 && !_context.Tb_BuyQuizzes
        //                                         .Any(bq => bq.UserId == userId && bq.QuizId == q.Id));
        //        }
        //        else if (category == "RecommendedQuizzes")
        //        {

        //            query = query.Where(q => q.IsRecommended == true);
        //        }
        //        else if (category == "FreeQuizzes")
        //        {

        //            query = query.Where(q => q.HeartCost > 0);
        //        }

        //        var metas = query
        //            .Select(q => new QuizMetaDto
        //            {
        //                Id = q.Id.ToString(),
        //                QuizId = q.QuizId ?? string.Empty,
        //                Title = q.QuizTitle,
        //                Description = q.Description ?? "",
        //                Icon = q.Icon ?? "",
        //                HeartCost = q.HeartCost,
        //            })
        //            .ToList();

        //        return ResponseData.GetSuccessResponse(metas, "Quizzes meta data fetched.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return ResponseData.ErrorResponse("Failed to fetch quiz metas", ex.Message);
        //    }
        //}















        //public ResponseModel GetQuizzesMeta()
        //{
        //    try
        //    {
        //        var metas = _context.Tb_Quizzes
        //            .Select(q => new QuizMetaDto
        //            {
        //                Id = q.Id.ToString(),

        //                QuizId = q.QuizId ?? string.Empty,
        //                Title = q.QuizTitle,
        //                Description = q.Description ?? "",
        //                Icon = q.Icon ?? ""
        //            })
        //            .ToList();

        //        return ResponseData.GetSuccessResponse(metas, "Quizzes meta data fetched.");
        //    }
        //    catch (Exception ex)
        //    {
        //        return ResponseData.ErrorResponse("Failed to fetch quiz metas", ex.Message);
        //    }
        //}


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
                    QuizId = quiz.QuizId ?? string.Empty,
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


        public ResponseModel ResultQuizPoints(ResultQuizPointsDto dto)
        {
            try
            {
               
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found");


                var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.QuizId == dto.QuizId);
                if (quiz == null)
                    return ResponseData.NotSuccessResponse("Quiz not found");

            
                //var alreadyPurchased = _context.Tb_BuyQuizzes
                //    .Any(x => x.UserId == dto.UserId && x.QuizId == quiz.Id);
                //if (!alreadyPurchased)
                //    return ResponseData.NotSuccessResponse("Quiz not owned");

              
                user.Points += dto.PointsToAdd;

                _context.SaveChanges();

               
                return ResponseData.GetSuccessResponse(new
                {
                    UpdatedPoints = user.Points
                }, "Points added successfully");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error rewarding points", ex.Message);
            }
        }






    }
}
