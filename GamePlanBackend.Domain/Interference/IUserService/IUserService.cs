using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.Tb_UserDto;

namespace GamePlanBackend.Domain.Interference.IUserService
{
    public interface IUserService
    {
        ResponseModel GetAll();
        ResponseModel GetById(int id);
        ResponseModel Update(UserDto dto);
        ResponseModel Delete(int id);
    }
}
