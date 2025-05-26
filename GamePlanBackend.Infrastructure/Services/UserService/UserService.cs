using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamePlanBackend.Application.Common.MiddleWare;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.Tb_UserDto;
using GamePlanBackend.Domain.Interference.IUserService;
using GamePlanBackend.Infrastructure.Data;

namespace GamePlanBackend.Infrastructure.Services.UserService
{
    public class UserService : IUserService
    {
        private readonly GamePlanBackendDbContext _context;

        public UserService(GamePlanBackendDbContext context)
        {
            _context = context;
        }

        public ResponseModel GetAll()
        {
            try
            {
                var users = _context.Tb_Users
                    .Select(u => new UserDto
                    {
                        Id = u.Id,
                        Name = u.Name ?? "",
                        Email = u.Email ?? "",
                        CreatedAt = u.CreatedAt

                    }).ToList();

                return ResponseData.GetSuccessResponse(users, "User list fetched successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching users", ex.Message);
            }
        }

        public ResponseModel GetById(int id)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                var dto = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name ?? "",
                    Email = user.Email ?? "",
                    CreatedAt = user.CreatedAt
                };

                return ResponseData.GetSuccessResponse(dto, "User fetched.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error fetching user", ex.Message);
            }
        }

        public ResponseModel Update(UserDto dto)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == dto.Id);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                user.Name = dto.Name;
                user.Email = dto.Email;
                _context.SaveChanges();

                return ResponseData.SaveResponse("User updated successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error updating user", ex.Message);
            }
        }

        public ResponseModel Delete(int id)
        {
            try
            {
                var user = _context.Tb_Users.FirstOrDefault(u => u.Id == id);
                if (user == null)
                    return ResponseData.NotSuccessResponse("User not found.");

                _context.Tb_Users.Remove(user);
                _context.SaveChanges();

                return ResponseData.SaveResponse("User deleted successfully.");
            }
            catch (Exception ex)
            {
                return ResponseData.ErrorResponse("Error deleting user", ex.Message);
            }
        }
    }

}
