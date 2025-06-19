using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.SpinRewardDtos;
using GamePlanBackend.Domain.Entities;
using GamePlanBackend.Domain.Interference.ISpinRewardService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.SpinRewardService
{
    public class SpinRewardService : ISpinRewardService
    {
        private readonly GamePlanBackendDbContext _context;

        public SpinRewardService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        // Fetch the latest spin status for a user
        public ResponseModel GetSpinStatus(int userId)
        {
            try
            {
                
                var lastSpin = _context.Tb_SpinRewards
                    .Where(r => r.UserId == userId)
                    .OrderByDescending(r => r.SpinTime)
                    .FirstOrDefault();

               
                if (lastSpin == null)
                {
                    return new ResponseModel
                    {
                        IsError = false,
                        DataModel = null,
                        ResponseMessage = "No spin yet"
                    };
                }

              
                return ResponseData.GetSuccessResponse(new
                {
                    lastSpinTime = lastSpin.SpinTime
                }, "Spin status fetched successfully.");
            }
            catch (Exception ex)
            {
               
                return ResponseData.ErrorResponse("Error fetching spin status", ex.Message);
            }
        }

      
        public ResponseModel SaveSpinResult(SpinResultDto dto)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.UserId);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                // Map SpinRewardDto to Tb_SpinReward
                var reward = new Tb_SpinReward
                {
                    UserId = dto.UserId,
                    Label = dto.Reward?.Label,
                    Type = dto.Reward?.Type,
                    DataJson = JsonSerializer.Serialize(dto.Reward?.Data),  // Serialize the Data
                    SpinTime = DateTime.UtcNow
                };

                _context.Tb_SpinRewards.Add(reward);
                _context.SaveChanges();

                return ResponseData.GetSuccessResponse(null, "Spin result saved successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error saving spin result", ex.Message);
            }
        }

    }
}
