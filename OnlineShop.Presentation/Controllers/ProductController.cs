using Azure.Core;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Application.Features.Products.Commands;
using OnlineShop.Application.Features.Products.DTOs;
using OnlineShop.Application.Features.Products.Queries;
using OnlineShop.Infrastructure.Persistence;
using OnlineShop.Infrastructure.Repositories;
using System;
using static OnlineShop.Application.Features.Products.Commands.CreateProductSPUHandler;

namespace OnlineShop.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private IProductSpuRepository ProductRepository;
        private IMediator mediator;
        public ProductController(IProductSpuRepository productRepository, IMediator mediator)
        {
            this.ProductRepository = productRepository;
            this.mediator = mediator;
        }


        [HttpGet("all")]
        public async Task<Result<GetProductsSPUResponse>> GetProducts()
        {
            GetProductsSPURequest request = new GetProductsSPURequest();
            Result<GetProductsSPUResponse> response = await this.mediator.Send(request);
            return response;
        }

        [HttpPost]
        public async Task<Result<CreateProductSPUResponse>> Create(CreateProductSPURequest request)
        {
            Result<CreateProductSPUResponse> response = await this.mediator.Send(request);
            return response;
        }


        [HttpGet("id")]
        public async Task<Result<GetProductSPUResponse>> GetProductSKUs(Guid SPUID)
        {
            GetProductSPURequest getProducrSPURequest = new GetProductSPURequest(SPUID);

            Result<GetProductSPUResponse> response = await this.mediator.Send(getProducrSPURequest);
            return response;
        }
    }
}
