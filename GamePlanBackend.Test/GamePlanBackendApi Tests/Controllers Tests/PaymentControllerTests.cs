using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Controllers;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Application.DTOs.PaymentDtos;
using GamePlanBackend.Domain.Interference.IPaymentService;

namespace GamePlanBackend.Api.Tests.Controllers
{
    public class PaymentControllerTests
    {
        private readonly Mock<IPaymentService> _mockPaymentService;
        private readonly PaymentController _controller;

        public PaymentControllerTests()
        {
            _mockPaymentService = new Mock<IPaymentService>();
            _controller = new PaymentController(_mockPaymentService.Object);
        }

        #region SavePayment Test Cases

        [Fact]
        public void SavePayment_ShouldReturnSuccess_WhenValidRequest()
        {
            
            var paymentDto = new PaymentDto
            {
                UserId = 1,
                Email = "test@example.com",
                ChecklistName = "Sample Checklist",
                ToolName = "Fitness Tool",
                Price = 19.99m,
                Status = "Paid",
                CreatedAt = DateTime.UtcNow
            };

            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Payment saved successfully"
            };

            _mockPaymentService.Setup(s => s.SavePayment(paymentDto))
                                .Returns(expectedResponse);

           
            var result = _controller.SavePayment(paymentDto) as ObjectResult;

         
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Payment saved successfully", response.Message);
        }

        [Fact]
        public void SavePayment_ShouldReturnError_WhenExceptionThrown()
        {
            
            var paymentDto = new PaymentDto
            {
                UserId = 1,
                Email = "test@example.com",
                Price = 19.99m
            };

            _mockPaymentService.Setup(s => s.SavePayment(paymentDto))
                                .Throws(new Exception("Error while saving payment"));

          
            var result = _controller.SavePayment(paymentDto) as ObjectResult;

          
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Contains("Error while saving payment", response.Message);
        }

        #endregion

        #region GetAllPayments Test Cases

        [Fact]
        public void GetAllPayments_ShouldReturnSuccess_WhenValidRequest()
        {
            
            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Payments fetched successfully"
            };

            _mockPaymentService.Setup(s => s.GetAllPayments())
                                .Returns(expectedResponse);

           
            var result = _controller.GetAllPayments() as ObjectResult;

      
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Payments fetched successfully", response.Message);
        }

        [Fact]
        public void GetAllPayments_ShouldReturnError_WhenExceptionThrown()
        {

            _mockPaymentService.Setup(s => s.GetAllPayments())
                                .Throws(new Exception("Error while fetching payments"));

           
            var result = _controller.GetAllPayments() as ObjectResult;

          
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Contains("Error while fetching payments", response.Message);
        }

        #endregion
    }
}
