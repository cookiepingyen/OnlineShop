using OnlineShop.Database.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Features.Products.DTOs
{
    public class ProductSpuDTO
    {
        public Guid Id { get; set; }

        public int SeqId { get; set; }

        public Guid CategoryId { get; set; }

        public string Name { get; set; }

        public int PriceMin { get; set; }

        public int PriceMax { get; set; }

        public string CoverImage { get; set; }

        public string Filter { get; set; }

        public virtual List<ProductSkuDTO> ProductSkus { get; set; } = new List<ProductSkuDTO>();

    }
}
