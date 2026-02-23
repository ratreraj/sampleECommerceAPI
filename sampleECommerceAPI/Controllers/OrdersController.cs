using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using sampleECommerceAPI.Models;
using sampleECommerceAPI.Repositories;

namespace sampleECommerceAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        [HttpGet]
        public IActionResult GetAll()
       => Ok(InMemoryStore.Orders);

        [HttpPost]
        public IActionResult Create(Order order)
        {
            order.TotalAmount = order.Items.Sum(i =>
                InMemoryStore.Products
                    .First(p => p.Id == i.ProductId).Price * i.Quantity);

            InMemoryStore.Orders.Add(order);

            return CreatedAtAction(nameof(GetAll), new { id = order.Id }, order);
        }
    }
}
