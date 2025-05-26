using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.AuthDtos;

namespace GamePlanBackend.Domain.Interference.IAuthService
{
    public interface IAuthService
    {
        ResponseModel Register(RegisterRequest request);
        ResponseModel Login(LoginRequest request);
    }
}
