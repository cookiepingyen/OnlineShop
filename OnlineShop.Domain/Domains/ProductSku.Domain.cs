namespace OnlineShop.Domain.Entities
{
    public partial class ProductSku
    {
        /// <summary>建立 SKU。請透過 ProductSpu.AddSku 加入所屬的 SPU。</summary>
        public static ProductSku Create(
            string productNo,
            int salePrice,
            int basePrice,
            string description,
            DateTime? saleStartAt,
            DateTime? saleEndAt,
            double height,
            double width,
            double length,
            string json,
            bool isSoldOut,
            string material)
        {
            return new ProductSku()
            {
                ProductNo = productNo,
                SalePrice = salePrice,
                BasePrice = basePrice,
                Description = description,
                SaleStartAt = saleStartAt,
                SaleEndAt = saleEndAt,
                Height = height,
                Width = width,
                Length = length,
                Json = json,
                IsSoldOut = isSoldOut,
                Material = material,
            };
        }
    }
}
