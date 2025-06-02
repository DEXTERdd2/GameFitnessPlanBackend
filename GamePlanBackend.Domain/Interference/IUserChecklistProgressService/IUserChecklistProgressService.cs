using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.UserChecklistProgressDtos;

namespace GamePlanBackend.Domain.Interference.IUserChecklistProgressService
{
    public interface IUserChecklistProgressService
    {
        ResponseModel GetUserChecklistProgress(int userId, string checklistId);
    
    }
}
