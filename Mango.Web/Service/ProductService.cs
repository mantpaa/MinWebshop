using Mango.Web.Service.IService;
using Mango.Web.Models;
using Mango.Web.Utility;

//using static Mango.Web.Utility.StaticDetails;

namespace Mango.Web.Service
{
    public class ProductService : IProductService
    {
        private readonly IBaseService _baseService;
        public ProductService(IBaseService baseService)
        {
            _baseService = baseService;
        }

    
        public async Task<ResponseDto?> GetProductByIdAsync(int id)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                APIType = StaticDetails.ApiType.GET,
                Url = StaticDetails.ProductAPIBase + "/api/product/" + id
            });
        }
        public async Task<ResponseDto?> GetProductAsync(string couponCode)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                APIType = StaticDetails.ApiType.GET,
                Url = StaticDetails.ProductAPIBase + "/api/product/GetByCode/" + couponCode
            });
        }
        public async Task<ResponseDto?> GetAllProductsAsync()
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                APIType = StaticDetails.ApiType.GET,
                Url = StaticDetails.ProductAPIBase + "/api/product"
            });
        }
        public async Task<ResponseDto?> CreateProductAsync(ProductDto productDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                APIType = StaticDetails.ApiType.POST,
                Url = StaticDetails.ProductAPIBase + "/api/product",
                Data = productDto
            });
        }
        public async Task<ResponseDto?> UpdateProductAsync(ProductDto productDto)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                APIType = StaticDetails.ApiType.PUT,
                Url = StaticDetails.ProductAPIBase + "/api/product",
                Data = productDto
            });
        }
        public async Task<ResponseDto?> DeleteProductAsync(int id)
        {
            return await _baseService.SendAsync(new RequestDto()
            {
                APIType = StaticDetails.ApiType.DELETE,
                Url = StaticDetails.ProductAPIBase + "/api/product/" + id,

            });
        }
    }
}
