using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.Tb_UserDto;
using GamePlanBackend.Application.DTOs.Tb_UserDtos;

namespace GamePlanBackend.Domain.Interference.IUserService
{
    public interface IUserService
    {
        ResponseModel GetAll();
        ResponseModel GetById(int id);
        ResponseModel Update(UpdateAccountRequest request);
        ResponseModel Delete(string email);
        ResponseModel GetProfile(int userId);
        ResponseModel UpdateProfile(UpdateUserProfileRequest request);
        ResponseModel GetUserAssets(int userId);
        ResponseModel DeductHearts(DeductHeartsRequest request);
        ResponseModel GetUserPoints(int userId);


    }
}
