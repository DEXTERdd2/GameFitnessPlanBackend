using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Controllers;
using GamePlanBackend.Application.Common.ResponseType;
using GamePlanBackend.Domain.Interference.IUserChecklistProgressService;

namespace GamePlanBackend.Api.Tests.Controllers
{
    public class ChecklistProgressControllerTests
    {
        private readonly Mock<IUserChecklistProgressService> _mockProgressService;
        private readonly ChecklistProgressController _controller;

        public ChecklistProgressControllerTests()
        {
            _mockProgressService = new Mock<IUserChecklistProgressService>();
            _controller = new ChecklistProgressController(_mockProgressService.Object);
        }

        #region Get Checklist Progress Test Cases

        [Fact]
        public void GetChecklistProgress_ShouldReturnSuccess_WhenValidRequest()
        {
            
            int userId = 1;
            string checklistId = "fitness-daily";
            var expectedResponse = new ResponseModel
            {
                statusCode = 200,
                Message = "Progress fetched successfully"
            };

            _mockProgressService.Setup(s => s.GetUserChecklistProgress(userId, checklistId))
                .Returns(expectedResponse);

          
            var result = _controller.GetChecklistProgress(userId, checklistId) as ObjectResult;

          
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Progress fetched successfully", response.Message);
        }

        [Fact]
        public void GetChecklistProgress_ShouldReturnError_WhenExceptionThrown()
        {
          
            int userId = 1;
            string checklistId = "fitness-daily";
            _mockProgressService.Setup(s => s.GetUserChecklistProgress(userId, checklistId))
                .Throws(new Exception("Something went wrong"));

          
            var result = _controller.GetChecklistProgress(userId, checklistId) as ObjectResult;
         
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Internal server error while fetching checklist progress. Something went wrong", response.Message);
        }
        #endregion
    }
}