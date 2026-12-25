namespace OnlineShop.Domain.Entities
{
    public partial class ProductSpu
    {
        public static ProductSpu Create(Guid categoryId, string name, int priceMin, int priceMax, string coverImage, string filter)
        {
            return new ProductSpu()
            {
                CategoryId = categoryId,
                Name = name,
                PriceMin = priceMin,
                PriceMax = priceMax,
                CoverImage = coverImage,
                Filter = filter,
            };
        }

        /// <summary>新增 SKU 到此 SPU 底下。SpuId 會在存檔時由 EF 透過 navigation 自動帶入。</summary>
        public void AddSku(ProductSku sku)
        {
            _productSkus.Add(sku);
        }
    }
}
