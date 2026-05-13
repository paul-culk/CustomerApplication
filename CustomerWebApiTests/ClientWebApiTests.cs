using CustomerWebApi.Controllers;
using CustomerWebApi.Models;
using CustomerWebApi.Repositories;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using Serilog.Core;
using System.Diagnostics;
using Xunit;

namespace CustomerWebApi.Tests
{
    public class CustomerControllerTests
    {
        private readonly Mock<ICustomerRepository> _repoMock;
        ///private readonly CustomerController controller;

        public CustomerControllerTests()
        {
            _repoMock = new Mock<ICustomerRepository>();
        }

        private CustomerController CreateController()
        {
            //Original
            //var logger = new Mock<ILogger<CustomerController>>();
            //return new CustomerController(logger.Object);

            
        
            var logger = new Mock<ILogger<CustomerController>>();
            var controller = new CustomerController(logger.Object, _repoMock.Object);
            //controller = new CustomerController(logger.Object, _repoMock.Object);

            //controller.ControllerContext = new ControllerContext
            //{ 
            //    HttpContext = new DefaultHttpContext()
            //};
            controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };

            return controller;
        }

        [Fact]
        public async Task Get_ReturnsEmptyList_WhenNoCustomersExist()
        {

            Debug.WriteLine("Starting test: Get_ReturnsEmptyList_WhenNoCustomersExist");
            var controller = CreateController();

            var clearResult = await controller.Delete(); // Clear any existing customers for a clean test
            var clearOk = Assert.IsType<OkResult>(clearResult);

            var result = await controller.Get();

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var customers = Assert.IsAssignableFrom<IEnumerable<Customer>>(ok.Value);
            Assert.Empty(customers);
        }

        [Fact]
        public async Task Post_AddsCustomer_AndReturnsCreated()
        {
            Debug.WriteLine("Starting test: Post_AddsCustomer_AndReturnsCreated");
            var controller = CreateController();

            var clearResult = await controller.Delete(); // Clear any existing customers for a clean test
            var clearOk = Assert.IsType<OkResult>(clearResult);

            var newCustomer = new Customer
            {
                Id = 1,
                Title = "Mr",
                Forename = "John",
                Surname = "Smith",
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await controller.Post(newCustomer);

            var created = Assert.IsType<CreatedAtActionResult>(result);
            var returnedCustomer = Assert.IsType<Customer>(created.Value);

            Assert.Equal(newCustomer.Id, returnedCustomer.Id);
        }

        [Fact]
        public async Task Post_ReturnsConflict_WhenDuplicateId()
        {
            Debug.WriteLine("Starting test: Post_ReturnsConflict_WhenDuplicateId");
            var controller = CreateController();

            var customer = new Customer
            {
                Id = 1,
                Title = "Mr",
                Forename = "John",
                Surname = "Smith",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await controller.Post(customer); // first insert

            var result = await controller.Post(customer); // duplicate

            var conflict = Assert.IsType<ConflictObjectResult>(result);
            Assert.IsType<ProblemDetails>(conflict.Value);
        }

        [Fact]
        public async Task  GetById_ReturnsCustomer_WhenExists()
        {
            Debug.WriteLine("Starting test: GetById_ReturnsCustomer_WhenExists");
            var controller = CreateController();

            var customer = new Customer
            {
                Id = 10,
                Title = "Ms",
                Forename = "Jane",
                Surname = "Doe",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await controller.Post(customer);

            var result = await controller.Get(10);

            var ok = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsType<Customer>(ok.Value);

            Assert.Equal(10, returned.Id);
        }

        [Fact]
        public async Task  GetById_ReturnsNotFound_WhenMissing()
        {
            Debug.WriteLine("Starting test: GetById_ReturnsNotFound_WhenMissing");
            var controller = CreateController();

            var result = await controller.Get(999);

            var notFound = Assert.IsType<NotFoundObjectResult>(result.Result);
            Assert.IsType<ProblemDetails>(notFound.Value);
        }

        [Fact]
        public async Task Put_UpdatesCustomer_WhenExists()
        {
            Debug.WriteLine("Starting test: Put_UpdatesCustomer_WhenExists");
            var controller = CreateController();

            var customer = new Customer
            {
                Id = 5,
                Title = "Mr",
                Forename = "Alan",
                Surname = "Turing",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await controller.Post(customer);

            var updated = new Customer
            {
                Id = 5,
                Title = "Dr",
                Forename = "Alan",
                Surname = "Turing",
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await controller.Put(updated);

            // As the PUT method returns IActionResult, we can check if the result is of type OkResult
            // NOT OkObjectResult which is used when the method returns ActionResult<T>
            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenMissing()
        {
            Debug.WriteLine("Starting test: Put_ReturnsNotFound_WhenMissing");
            var controller = CreateController();

            var updated = new Customer
            {
                Id = 999,
                Title = "Mr",
                Forename = "Ghost",
                Surname = "User",
                CreatedAt = DateTimeOffset.UtcNow
            };

            var result = await controller.Put(updated);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.IsType<ProblemDetails>(notFound.Value);
        }

        [Fact]
        public async Task Delete_RemovesCustomer_WhenExists()
        {
            Debug.WriteLine("Starting test: Delete_RemovesCustomer_WhenExists");
            var controller = CreateController();

            var customer = new Customer
            {
                Id = 7,
                Title = "Mr",
                Forename = "Bob",
                Surname = "Marley",
                CreatedAt = DateTimeOffset.UtcNow
            };

            await controller.Post(customer);

            var result = await controller.Delete(7);

            Assert.IsType<OkResult>(result);
        }

        [Fact]
        public async Task  Delete_ReturnsNotFound_WhenMissing()
        {
            Debug.WriteLine("Starting test: Delete_ReturnsNotFound_WhenMissing");
            var controller = CreateController();

            var result = await controller.Delete(123);

            var notFound = Assert.IsType<NotFoundObjectResult>(result);
            Assert.IsType<ProblemDetails>(notFound.Value);
        }
    }
}

