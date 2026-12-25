using Azure.Core;
using Azure.Identity;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OnlineShop.Application.Common.Models;
using OnlineShop.Domain.Entities;
using OnlineShop.Presentation.Common;
using static OnlineShop.Application.Features.Users.Commands.ActiveUserHandler;
using static OnlineShop.Application.Features.Products.Commands.CreateProductSPUHandler;
using static OnlineShop.Application.Features.Users.Commands.CreateUserHandler;

namespace OnlineShop.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserController : ControllerBase
    {
        private IMediator mediator;
        public UserController(IMediator mediator)
        {
            this.mediator = mediator;
        }



        [HttpPost("register")]
        public async Task<IActionResult> Create(CreateUserRequest request)
        {
            Result<User> response = await this.mediator.Send(request);
            if (response.IsFailure)
                return this.ToProblem(response.Error);

            return Ok("新增成功");
        }

        [HttpGet("active")]
        public async Task<IActionResult> ActiveAccount(string token)
        {
            ActiveUserRequest activeUserRequest = new ActiveUserRequest(token);

            Result<string> response = await this.mediator.Send(activeUserRequest);
            if (response.IsFailure)
                return this.ToProblem(response.Error);

            return Ok(response.Value);
        }


    }
}
