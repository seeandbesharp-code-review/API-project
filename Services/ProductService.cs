using AutoMapper;
using Dto;
using Model;
using Repository;
using Repository.Models;

namespace Services
{
    public class ProductService : IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;

        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<(IEnumerable<DtoProduct_Id_Name_Category_Price_Desc_Image>, int TotalCount)> GetProducts(int position, int skip, string? desc, int? minPrice, int? maxPrice, int?[] categoryIds)
        {
            var products = await _productRepository.getProducts(position, skip, desc, minPrice, maxPrice, categoryIds);
            var result = _mapper.Map<List<Product>, List<DtoProduct_Id_Name_Category_Price_Desc_Image>>(products.Items);
            return (result, products.TotalCount);
        }

        public async Task<Product> AddNewProduct(Product product)
        {
            // Implementation pending
            return null;
        }
    }
}
