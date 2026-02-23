using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using sampleECommerceAPI.Repositories;

namespace sampleECommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoriesController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
        => Ok(InMemoryStore.Categories);

        [HttpGet("{id}")]
        public IActionResult GetById(Guid id)
        {
            var category = InMemoryStore.Categories.FirstOrDefault(c => c.Id == id);
            if (category == null)
                return NotFound();

            return Ok(category);
        }
    }
}
