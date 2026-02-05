using karaikudi.DTO;
using karaikudi.Service;
using Microsoft.AspNetCore.Mvc;

namespace karaikudi.Controllers
{
    [ApiController]
    [Route("api/business")]
    public class BusinessController : ControllerBase
    {
        private readonly IBusinessService _service;

        public BusinessController(IBusinessService service)
        {
            _service = service;
        }

        // ✅ CREATE BUSINESS (categoryId URL-la)
        [HttpPost("category/{categoryId}")]
        public async Task<IActionResult> Create(
            int categoryId,
            CreateBusinessDto dto)
        {
            var id = await _service.CreateAsync(categoryId, dto);
            return Ok(new { id });
        }

        // ✅ GET BY CATEGORY (Customer tab click)
        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(int categoryId)
        {
            var data = await _service.GetByCategoryAsync(categoryId);
            return Ok(data);
        }

        // ✅ UPDATE
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(long id, UpdateBusinessDto dto)
        {
            var result = await _service.UpdateAsync(id, dto);
            return Ok(result);
        }

        // ✅ DELETE
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var result = await _service.DeleteAsync(id);
            return Ok(result);
        }
    }
}
