using karaikudi.DTO;
using karaikudi.Service;
using Microsoft.AspNetCore.Mvc;

namespace karaikudi.Controllers
{
    [ApiController]
    [Route("api/categories")]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _service;

        public CategoryController(ICategoryService service)
        {
            _service = service;
        }

        // ✅ ONLY CATEGORY CREATE
        [HttpPost]
        public async Task<IActionResult> Create(CreateCategoryDto dto)
        {
            var id = await _service.CreateAsync(dto);
            return Ok(new { id });
        }

        // ✅ GET ALL CATEGORIES (UI tabs)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _service.GetAllAsync());
        }
    }
}
