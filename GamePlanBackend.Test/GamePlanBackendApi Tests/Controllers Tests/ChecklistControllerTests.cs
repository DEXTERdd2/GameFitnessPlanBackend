using Moq;
using Xunit;
using Microsoft.AspNetCore.Mvc;
using GamePlanBackend.Controllers;
using GamePlanBackend.Domain.Interference.IChecklistService;
using GamePlanBackend.Application.DTOs.ChecklistDtos;
using GamePlanBackend.Application.Common.ResponseType;
using System;

namespace GamePlanBackend.Api.Tests.Controllers
{
    public class ChecklistControllerTests
    {
        private readonly Mock<IChecklistService> _mockChecklistService;
        private readonly ChecklistController _controller;

        public ChecklistControllerTests()
        {
            _mockChecklistService = new Mock<IChecklistService>();
            _controller = new ChecklistController(_mockChecklistService.Object);
        }

        #region Add Checklist Test Cases

        [Fact]
        public void Add_ShouldReturnSuccess_WhenValidRequest()
        {
            var checklistDto = new ChecklistDto
            {
                Id = 1,
                ChecklistId = "CHK123",
                Title = "Sample Checklist",
                Description = "This is a sample checklist",
                Icon = "sample-icon.png",
                Price = 19.99m,
                Type = "Standard",
                Variant = "Basic",
                CreatedAt = DateTime.UtcNow
            };
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "Checklist added successfully" };

            _mockChecklistService.Setup(service => service.AddChecklist(It.IsAny<ChecklistDto>()))
                .Returns(expectedResponse);
            var result = _controller.Add(checklistDto) as ObjectResult;  
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode); 
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Checklist added successfully", response.Message);
        }

        [Fact]
        public void Add_ShouldReturnError_WhenExceptionThrown()
        {
            var checklistDto = new ChecklistDto {
                Id = 1,
                ChecklistId = "CHK123",
                Title = "Sample Checklist",
                Description = "This is a sample checklist",
                Icon = "sample-icon.png",
                Price = 19.99m,
                Type = "Standard",
                Variant = "Basic",
                CreatedAt = DateTime.UtcNow
            };
            _mockChecklistService.Setup(service => service.AddChecklist(It.IsAny<ChecklistDto>()))
                .Throws(new Exception("Internal error while adding checklist"));
            var result = _controller.Add(checklistDto) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Internal server error: Internal error while adding checklist", response.Message);
        }


        #endregion

        #region Get Checklist By Id Test Cases

        [Fact]
        public void GetById_ShouldReturnSuccess_WhenValidRequest()
        {
            var checklistId = "123";
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "Checklist found" };

            _mockChecklistService.Setup(service => service.GetChecklistById(It.IsAny<string>()))
                .Returns(expectedResponse);
            var result = _controller.GetById(checklistId) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Checklist found", response.Message);
        }

        [Fact]
        public void GetById_ShouldReturnError_WhenExceptionThrown()
        {
            var checklistId = "123"; 
            _mockChecklistService.Setup(service => service.GetChecklistById(It.IsAny<string>()))
                .Throws(new Exception("Internal error while fetching checklist by ID"));  
            var result = _controller.GetById(checklistId) as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode); 
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Internal server error: Internal error while fetching checklist by ID", response.Message); 
        }


        #endregion

        #region Get All Checklists Test Cases

        [Fact]
        public void GetAll_ShouldReturnSuccess_WhenValidRequest()
        {
            var expectedResponse = new ResponseModel { statusCode = 200, Message = "All checklists fetched successfully" };

            _mockChecklistService.Setup(service => service.GetAllChecklists())
                .Returns(expectedResponse);

            var result = _controller.GetAll() as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(200, result.StatusCode);
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("All checklists fetched successfully", response.Message);
        }

        [Fact]
        public void GetAll_ShouldReturnError_WhenExceptionThrown()
        {
            _mockChecklistService.Setup(service => service.GetAllChecklists())
                .Throws(new Exception("Internal error while fetching all checklists"));
            var result = _controller.GetAll() as ObjectResult;
            Assert.NotNull(result);
            Assert.Equal(500, result.StatusCode); 
            var response = result.Value as ResponseModel;
            Assert.NotNull(response);
            Assert.Equal("Internal server error: Internal error while fetching all checklists", response.Message);
        }

        #endregion
    }
}
