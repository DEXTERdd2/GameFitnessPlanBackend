using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Controllers;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Domain.Interference.IPaymentService;

namespace GamePlanBackend.Api.Tests.Controllers
{
    public class PaidItemsControllerTests
    {
        private readonly Mock<IPaidItemsService> _mockPaidItemsService;
        private readonly PaidItemsController _controller;

        public PaidItemsControllerTests()
        {
            _mockPaidItemsService = new Mock<IPaidItemsService>();
            _controller = new PaidItemsController(_mockPaidItemsService.Object);
        }

        #region GetPaidItems Test Cases

        [Fact]
        public void GetPaidItems_ShouldReturnSuccess_WhenValidRequest()
        {
    
            int userId = 1;
            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Paid items fetched successfully"
            };

            _mockPaidItemsService.Setup(s => s.GetPaidItems(userId))
                                 .Returns(expectedResponse);

           
            var result = _controller.GetPaidItems(userId) as ObjectResult;

   
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Paid items fetched successfully", response.Message);
        }

        [Fact]
        public void GetPaidItems_ShouldReturnError_WhenExceptionThrown()
        {
           
            int userId = 1;
            _mockPaidItemsService.Setup(s => s.GetPaidItems(userId))
                                 .Throws(new Exception("Error fetching paid items"));

            
            var result = _controller.GetPaidItems(userId) as ObjectResult;

            
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Contains("Error fetching paid items", response.Message);
        }

        #endregion
    }
}
