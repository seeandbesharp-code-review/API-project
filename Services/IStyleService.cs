using Dto;

namespace Services
{
    public interface IStyleService
    {
        Task<IEnumerable<DtoStyleIdName>> GetCategories();
    }
}