using AutoMapper;
using Dto;
using Repository;
using Repository.Models;

namespace Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<DtoCategory_Name_Id>> GetCategories()
        {
            var categories = await _categoryRepository.GetCategories();
            var result = _mapper.Map<List<Category>, List<DtoCategory_Name_Id>>(categories);
            return result;
        }
    }
}
