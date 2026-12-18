using Mapster;
using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Application.Features.Products.DTOs;
using OnlineShop.Database.Entities;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static OnlineShop.Application.Features.Products.Commands.CreateProductSPUHandler;

namespace OnlineShop.Application.Features.Products.Commands
{
    public record CreateProductSPURequest(Guid categoryId, string name, int priceMin, int priceMax, string coverImage, string filter, ICollection<ProductSkuDTO> productSkus) : IRequest<Result<CreateProductSPUResponse>>;
    public record CreateProductSPUResponse(Guid productId, string productName);
    public class CreateProductSPUHandler : IRequestHandler<CreateProductSPURequest, Result<CreateProductSPUResponse>>
    {
        public IProductSpuRepository productRepository { get; set; }
        public CreateProductSPUHandler(IProductSpuRepository productRepository)
        {
            this.productRepository = productRepository;
        }

        public async Task<Result<CreateProductSPUResponse>> Handle(CreateProductSPURequest request, CancellationToken cancellationToken)
        {
            ProductSpu productSpu = new ProductSpu()
            {
                CategoryId = request.categoryId,
                Name = request.name,
                PriceMin = request.priceMin,
                PriceMax = request.priceMax,
                CoverImage = request.coverImage,
                Filter = request.filter,
                ProductSkus = request.productSkus.Adapt<List<ProductSku>>()
            };
            await productRepository.CreateProduct(productSpu);

            return Result<CreateProductSPUResponse>.Success(new CreateProductSPUResponse(productSpu.Id, productSpu.Name));
        }
    }
}
