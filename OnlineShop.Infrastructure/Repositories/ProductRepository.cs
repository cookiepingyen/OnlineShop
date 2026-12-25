using Mapster;
using Microsoft.EntityFrameworkCore;
using OnlineShop.Application.Contracts.Data.Repositories;
using OnlineShop.Application.Features.Products.DTOs;
using OnlineShop.Infrastructure.Persistence;
using OnlineShop.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Infrastructure.Repositories
{
    public class ProductSpuRepository : IProductSpuRepository
    {
        public DBContext db;
        public ProductSpuRepository(DBContext db)
        {
            this.db = db;
        }

        public Task<List<ProductSpuDTO>> GetProducts()
        {
            return db.ProductSpus.Take(10).ProjectToType<ProductSpuDTO>().ToListAsync();
        }


        public Task<ProductSpuDTO> GetProduct(Guid spuId)
        {
            return db.ProductSpus
                    .Where(x => x.Id == spuId)
                    .ProjectToType<ProductSpuDTO>()
                    .FirstOrDefaultAsync();
        }

        public async Task CreateProduct(ProductSpu productSpu)
        {
            db.ProductSpus.Add(productSpu);
            await db.SaveChangesAsync();
        }


        public async Task CreateUser(User user)
        {
            db.Users.Add(user);
            await db.SaveChangesAsync();
        }

    }
}
