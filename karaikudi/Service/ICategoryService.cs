using karaikudi.DTO;
using karaikudi.Models;

namespace karaikudi.Service
{
    public interface ICategoryService
    {
        Task<int> CreateAsync(CreateCategoryDto dto);
        Task<List<Category>> GetAllAsync();
    }

}
