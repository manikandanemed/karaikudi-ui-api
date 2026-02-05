using karaikudi.DTO;
using karaikudi.Models;
using karaikudi.Repository;

namespace karaikudi.Service
{
    public class CategoryService : ICategoryService
    {
        private readonly IGenericRepository<Category> _repo;

        public CategoryService(IGenericRepository<Category> repo)
        {
            _repo = repo;
        }

        public async Task<int> CreateAsync(CreateCategoryDto dto)
        {
            var category = new Category
            {
                Name = dto.Name,
                IsActive = true
            };

            var result = await _repo.AddAsync(category);
            return result.Id;
        }

        public async Task<List<Category>> GetAllAsync()
        {
            var data = await _repo.GetAllAsync();
            return data.Where(x => x.IsActive).ToList();
        }
    }

}
