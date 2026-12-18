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
using static OnlineShop.Application.Features.Products.Commands.CreateProductSPUHandler;

namespace OnlineShop.Application.Features.Products.Queries
{
    public record GetProductSPURequest(Guid SpuID) : IRequest<Result<GetProductSPUResponse>>;
    public record GetProductSPUResponse(ProductSpuDTO product);

    internal class GetProductSPUHandler : IRequestHandler<GetProductSPURequest, Result<GetProductSPUResponse>>
    {
        public IProductSpuRepository productRepository { get; set; }
        public GetProductSPUHandler(IProductSpuRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<Result<GetProductSPUResponse>> Handle(GetProductSPURequest request, CancellationToken cancellationToken)
        {
            var productSkus = await productRepository.GetProduct(request.SpuID);

            GetProductSPUResponse getProducrSPUResponse = new GetProductSPUResponse(productSkus);

            return Result<GetProductSPUResponse>.Success(getProducrSPUResponse);
        }
    }



}
