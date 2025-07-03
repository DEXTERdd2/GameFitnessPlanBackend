using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Controllers;
using GamePlanBackend.Domain.Interference.IAuthService;
using GamePlanBackend.Application.DTOs.AuthDtos;
using GamePlanBackend.Application.Common.ResponseType;

namespace GamePlanBackend.Api.Tests.Controllers
{
    public class AuthControllerTests
    {
        private readonly Mock<IAuthService> _mockAuthService;
        private readonly AuthController _controller;

        public AuthControllerTests()
        {
            _mockAuthService = new Mock<IAuthService>();
            _controller = new AuthController(_mockAuthService.Object);
        }
        #region Register Test Cases

        [Fact]
        public void Register_ShouldReturnSuccess_WhenValidRequest()
        {
            var registerRequest = new RegisterRequest { Name = "Test User", Email = "test@example.com", Password = "Password123" };
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "Registration successful" };

            _mockAuthService.Setup(service => service.Register(It.IsAny<RegisterRequest>()))
                .Returns(expectedResponse);
            var result = _controller.Register(registerRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Registration successful", response.Message);
        }

        [Fact]
        public void Register_ShouldReturnError_WhenExceptionThrown()
        {
            var registerRequest = new RegisterRequest { Name = "Test User", Email = "test@example.com", Password = "Password123" };
            _mockAuthService.Setup(service => service.Register(It.IsAny<RegisterRequest>()))
                .Throws(new Exception("Registration failed"));
            var result = _controller.Register(registerRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Registration failed: Registration failed", response.Message);
        }

        #endregion

        #region OAuthLogin Test Cases

        [Fact]
        public void OAuthLogin_ShouldReturnSuccess_WhenValidRequest()
        {
            var oauthLoginRequest = new OAuthLoginRequest { Email = "test@example.com" };
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "OAuth login successful" };
            _mockAuthService.Setup(service => service.OAuthLogin(It.IsAny<OAuthLoginRequest>()))
                .Returns(expectedResponse);
            var result = _controller.OAuthLogin(oauthLoginRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("OAuth login successful", response.Message);
        }

        [Fact]
        public void OAuthLogin_ShouldReturnError_WhenExceptionThrown()
        {
            var oauthLoginRequest = new OAuthLoginRequest { Email = "test@example.com" };
            _mockAuthService.Setup(service => service.OAuthLogin(It.IsAny<OAuthLoginRequest>()))
                .Throws(new Exception("OAuth login failed"));
            var result = _controller.OAuthLogin(oauthLoginRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("OAuth login failed: OAuth login failed", response.Message); 
        }

        #endregion

        #region UpdateProfile Test Cases

        [Fact]
        public void UpdateProfile_ShouldReturnSuccess_WhenValidRequest()
        {
            var updateProfileRequest = new UpdateProfileRequest { UserId = 1, DisplayName = "Updated User", DateOfBirth = DateTime.Now.AddYears(-25) };
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "Profile updated successfully" };
            _mockAuthService.Setup(service => service.UpdateUserProfile(It.IsAny<UpdateProfileRequest>()))
                .Returns(expectedResponse);
            var result = _controller.UpdateProfile(updateProfileRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Profile updated successfully", response.Message);
        }

        [Fact]
        public void UpdateProfile_ShouldReturnError_WhenExceptionThrown()
        {
            var updateProfileRequest = new UpdateProfileRequest { UserId = 1, DisplayName = "Updated User", DateOfBirth = DateTime.Now.AddYears(-25) };
            _mockAuthService.Setup(service => service.UpdateUserProfile(It.IsAny<UpdateProfileRequest>()))
                .Throws(new Exception("Profile update failed"));
            var result = _controller.UpdateProfile(updateProfileRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode); 
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Profile update failed: Profile update failed", response.Message);
        }

        #endregion

        #region Login Test Cases

        [Fact]
        public void Login_ShouldReturnSuccess_WhenValidRequest()
        {
            var loginRequest = new LoginRequest { email = "test@example.com", password = "Password123" };
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "Login successful" };

            _mockAuthService.Setup(service => service.Login(It.IsAny<LoginRequest>()))
                .Returns(expectedResponse);
            var result = _controller.Login(loginRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Login successful", response.Message);
        }

        [Fact]
        public void Login_ShouldReturnError_WhenExceptionThrown()
        {
            var loginRequest = new LoginRequest { email = "test@example.com", password = "Password123" };
            _mockAuthService.Setup(service => service.Login(It.IsAny<LoginRequest>()))
                .Throws(new Exception("Login failed"));
            var result = _controller.Login(loginRequest) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Login failed: Login failed", response.Message);
        }
        #endregion
    }
}
