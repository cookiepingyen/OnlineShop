using Mapster;
using MediatR;
using OnlineShop.Application.Common.Models;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Application.Features.Products.DTOs;
using OnlineShop.Domain.Entities;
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
            ProductSpu productSpu = ProductSpu.Create(request.categoryId, request.name, request.priceMin, request.priceMax, request.coverImage, request.filter);

            foreach (ProductSkuDTO sku in request.productSkus)
            {
                productSpu.AddSku(ProductSku.Create(
                    sku.ProductNo, sku.SalePrice, sku.BasePrice, sku.Description,
                    sku.SaleStartAt, sku.SaleEndAt, sku.Height, sku.Width, sku.Length,
                    sku.Json, sku.IsSoldOut, sku.Material));
            }

            await productRepository.CreateProduct(productSpu);

            return Result<CreateProductSPUResponse>.Success(new CreateProductSPUResponse(productSpu.Id, productSpu.Name));
        }
    }
}
