using OnlineShop.Application.Features.Products.DTOs;
using OnlineShop.Database.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Contracts.Data.Repositories
{
    public interface IProductSpuRepository
    {
        public Task<List<ProductSpuDTO>> GetProducts();
        public Task<ProductSpuDTO> GetProduct(Guid spuId);
        public Task CreateProduct(ProductSpu productSpu);
    }
}
