using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Controllers;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.ForgetPasswordDto;
using GamePlanBackend.Domain.Interference.IForgetPassword;

namespace GamePlanBackend.Api.Tests.Controllers
{
    public class ForgetPasswordControllerTests
    {
        private readonly Mock<IForgetPassword> _mockService;
        private readonly ForgetPasswordController _controller;

        public ForgetPasswordControllerTests()
        {
            _mockService = new Mock<IForgetPassword>();
            _controller = new ForgetPasswordController(_mockService.Object);
        }

        #region RequestResetCode Test Cases

        [Fact]
        public async Task RequestResetCode_ShouldReturnSuccess_WhenValidRequest()
        {
            // Arrange
            var request = new RequestResetCodeDto { Email = "test@example.com" };
            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Reset code sent successfully"
            };

            _mockService.Setup(s => s.RequestResetCodeAsync(It.IsAny<RequestResetCodeDto>()))
                        .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.RequestResetCode(request) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Reset code sent successfully", response.Message);
        }

        [Fact]
        public async Task RequestResetCode_ShouldReturnError_WhenExceptionThrown()
        {
            // Arrange
            var request = new RequestResetCodeDto { Email = "test@example.com" };

            _mockService.Setup(s => s.RequestResetCodeAsync(It.IsAny<RequestResetCodeDto>()))
                        .ThrowsAsync(new Exception("Service failed"));

            // Act
            var result = await _controller.RequestResetCode(request) as ObjectResult;

            // Assert
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Contains("Service failed", response.Message);
        }

        #endregion

        #region VerifyResetCode Test Cases

        [Fact]
        public void VerifyResetCode_ShouldReturnSuccess_WhenValidRequest()
        {
           
            var request = new VerifyResetCodeDto { Email = "test@example.com", Code = "123456" };
            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Reset code verified successfully"
            };

            _mockService.Setup(s => s.VerifyResetCode(It.IsAny<VerifyResetCodeDto>()))
                        .Returns(expectedResponse);

            var result = _controller.VerifyResetCode(request) as ObjectResult;

            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Reset code verified successfully", response.Message);
        }

        [Fact]
        public void VerifyResetCode_ShouldReturnError_WhenExceptionThrown()
        {
            
            var request = new VerifyResetCodeDto { Email = "test@example.com", Code = "123456" };
            _mockService.Setup(s => s.VerifyResetCode(It.IsAny<VerifyResetCodeDto>()))
                        .Throws(new Exception("Verification failed"));

           
            var result = _controller.VerifyResetCode(request) as ObjectResult;

           
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Contains("Verification failed", response.Message);
        }

        #endregion

        #region ResetPassword Test Cases

        [Fact]
        public void ResetPassword_ShouldReturnSuccess_WhenValidRequest()
        {
            
            var request = new ResetPasswordDto { Email = "test@example.com", NewPassword = "NewPassword123" };
            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Password reset successfully"
            };

            _mockService.Setup(s => s.ResetPassword(It.IsAny<ResetPasswordDto>()))
                        .Returns(expectedResponse);

          
            var result = _controller.ResetPassword(request) as ObjectResult;

           
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Password reset successfully", response.Message);
        }

        [Fact]
        public void ResetPassword_ShouldReturnError_WhenExceptionThrown()
        {
           
            var request = new ResetPasswordDto { Email = "test@example.com", NewPassword = "NewPassword123" };
            _mockService.Setup(s => s.ResetPassword(It.IsAny<ResetPasswordDto>()))
                        .Throws(new Exception("Password reset failed"));

           
            var result = _controller.ResetPassword(request) as ObjectResult;

            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Contains("Password reset failed", response.Message);
        }

        #endregion
    }
}
