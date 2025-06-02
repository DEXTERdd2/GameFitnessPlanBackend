using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ChecklistDtos;

namespace GamePlanBackend.Domain.Interference.IChecklistService
{
    public interface IChecklistService
    {
        ResponseModel AddChecklist(ChecklistDto dto);
        ResponseModel GetChecklistById(string checklistId);
        ResponseModel GetAllChecklists();
    }
}