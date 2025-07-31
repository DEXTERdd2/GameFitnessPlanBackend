using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.QuizDtos;
using GamePlanBackend.Application.DTOs.Tb_QuizDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IQuizService;
using GamePlanBackend.Infrastructure.Data;
using Newtonsoft.Json;

namespace GamePlanBackend.Infrastructure.Services.QuizService
{
    public class QuizService : IQuizService
    {
        private readonly GamePlanBackendDbContext _context;

        public QuizService(GamePlanBackendDbContext context)
        {
            _context = context;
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

        public ResponseModel GetQuizzesMeta()
        {
            try
            {
                var metas = _context.Tb_Quizzes
                    .Select(q => new QuizMetaDto
                    {
                        Id = q.Id.ToString(),

                        QuizId = q.QuizId ?? string.Empty,
                        Title = q.QuizTitle,
                        Description = q.Description ?? "",
                        Icon = q.Icon ?? ""
                    })
                    .ToList();

                return ResponseData.GetSuccessResponse(metas, "Quizzes meta data fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch quiz metas", ex.Message);
            }
        }


        public ResponseModel GetQuizById(int id)
        {
            try
            {
                var quiz = _context.Tb_Quizzes.FirstOrDefault(q => q.Id == id);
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
