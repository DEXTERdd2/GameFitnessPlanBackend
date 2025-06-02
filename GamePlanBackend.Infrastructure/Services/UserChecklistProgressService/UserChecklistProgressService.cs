using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.UserChecklistProgressDtos;
using GamePlanBackend.Domain.Interference.IUserChecklistProgressService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.UserChecklistProgressService
{
    public class UserChecklistProgressService : IUserChecklistProgressService
    {
        private readonly GamePlanBackendDbContext _context;

        public UserChecklistProgressService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel GetUserChecklistProgress(int userId, string checklistStringId)
        {
            try
            {
                var checklist = _context.Tb_Checklists.FirstOrDefault(c => c.ChecklistId == checklistStringId);
                if (checklist == null)
                    return ResponseData.ErrorResponse("Checklist not found.");

                var progress = _context.Tb_UserChecklistProgresses
                    .FirstOrDefault(x => x.UserId == userId && x.ChecklistId == checklist.Id);

               
                int paidProgress = progress?.ProgressCurrent ?? 2;

                int totalSteps = 3;

                var stepStatusList = new List<UserStepStatusDto>();

                for (int step = 1; step <= totalSteps; step++)
                {
                    bool unlocked = step <= 2 || step <= paidProgress;
                    stepStatusList.Add(new UserStepStatusDto
                    {
                        StepNumber = step,
                        Unlocked = unlocked
                    });
                }

                var dto = new UserChecklistProgressDto
                {
                    ChecklistId = checklistStringId,
                    ProgressCurrent = paidProgress,
                    StepStatus = stepStatusList
                };

                return ResponseData.GetSuccessResponse(dto, "User checklist progress fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch user checklist progress.", ex.Message);
            }
        }



    }
}
