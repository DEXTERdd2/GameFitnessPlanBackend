using System;
using System.Collections.Generic;
using System.Linq;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ChecklistDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.IChecklistService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.ChecklistService
{
    public class ChecklistService : IChecklistService
    {
        private readonly GamePlanBackendDbContext _context;

        public ChecklistService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel AddChecklist(ChecklistDto dto)
        {
            try
            {
                var checklist = new Tb_Checklist
                {
                    ChecklistId = dto.ChecklistId,
                    Title = dto.Title,
                    Description = dto.Description,
                    Icon = dto.Icon,
                    PriceCents = dto.Price,
                    Type = dto.Type,
                    Variant = dto.Variant,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Tb_Checklists.Add(checklist);
                _context.SaveChanges();

                return ResponseData.SaveResponse("Checklist added successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to add checklist", ex.Message);
            }
        }

        public ResponseModel GetChecklistById(string checklistId)
        {
            try
            {
                var checklist = _context.Tb_Checklists.FirstOrDefault(c => c.ChecklistId == checklistId);
                if (checklist == null)
                    return ResponseData.ErrorResponse("Checklist not found.");

                var dto = new ChecklistDto
                {
                    Id = checklist.Id,
                    ChecklistId = checklist.ChecklistId,
                    Title = checklist.Title,
                    Description = checklist.Description,
                    Icon = checklist.Icon,
                    Price = checklist.PriceCents,
                    Type = checklist.Type,
                    Variant = checklist.Variant,
                    CreatedAt = checklist.CreatedAt
                };

                return ResponseData.GetSuccessResponse(dto, "Checklist fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch checklist", ex.Message);
            }
        }


        public ResponseModel GetAllChecklists()
        {
            try
            {
                var checklists = _context.Tb_Checklists
                    .Select(c => new ChecklistDto
                    {
                        Id = c.Id,
                        ChecklistId = c.ChecklistId,
                        Title = c.Title,
                        Description = c.Description,
                        Icon = c.Icon,
                        Price = c.PriceCents,
                        Type = c.Type,
                        Variant = c.Variant,
                        CreatedAt = c.CreatedAt
                    })
                    .ToList();

                return ResponseData.GetSuccessResponse(checklists, "All checklists fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Failed to fetch checklists", ex.Message);
            }
        }
    }
}