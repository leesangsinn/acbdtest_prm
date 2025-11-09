using BusinessObject.Models;
using Microsoft.AspNetCore.Mvc;
using Repositories.Orders;
using System.Threading.Tasks;

namespace eStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderDetailsController : ControllerBase
    {
        private readonly IOrderRepository _repository = new OrderRepository();

        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderDetailByOrderId(int id)
        {
            var order = await _repository.GetOrderDetailsByOderIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
    }
}
