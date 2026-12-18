using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Application.Features.Products.DTOs;
using OnlineShop.Database.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OnlineShop.Application.Features.Users.Commands.CreateUserHandler;

namespace OnlineShop.Application.Features.Products.Queries
{
    public record GetProductsSPURequest() : IRequest<Result<GetProductsSPUResponse>>;
    public record GetProductsSPUResponse(List<ProductSpuDTO> products);
    public class GetProductsSPUHandler : IRequestHandler<GetProductsSPURequest, Result<GetProductsSPUResponse>>
    {
        public IProductSpuRepository productRepository { get; set; }
        public GetProductsSPUHandler(IProductSpuRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<Result<GetProductsSPUResponse>> Handle(GetProductsSPURequest request, CancellationToken cancellationToken)
        {
            var productSpus = await productRepository.GetProducts();
            GetProductsSPUResponse getProductSPUResponse = new GetProductsSPUResponse(productSpus);
            return Result<GetProductsSPUResponse>.Success(getProductSPUResponse);
        }
    }
}
