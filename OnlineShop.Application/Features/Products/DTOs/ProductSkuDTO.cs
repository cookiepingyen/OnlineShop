using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineShop.Application.Features.Products.DTOs
{
    public class ProductSkuDTO
    {
        public Guid Id { get; set; }

        public int SeqId { get; set; }

        public Guid SpuId { get; set; }

        public string ProductNo { get; set; }

        public int SalePrice { get; set; }

        public int BasePrice { get; set; }

        public string Description { get; set; }

        public DateTime? SaleStartAt { get; set; }

        public DateTime? SaleEndAt { get; set; }

        public double Height { get; set; }

        public double Width { get; set; }

        public double Length { get; set; }

        public string Json { get; set; }

        public bool IsSoldOut { get; set; }

        public string Material { get; set; }
    }
}
