using AutoMapper;
using BusinessObject.Models;
using DataAccess.DTO.Orders;
using Microsoft.AspNetCore.Mvc;
using Repositories.Orders;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace eStoreAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrdersController : ControllerBase
    {
        private readonly IMapper _mapper;
        private readonly IOrderRepository _repository = new OrderRepository();

        public OrdersController(IMapper mapper)
        {
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Order>>> GetOrders(
        [FromQuery] DateTime? startDate,
        [FromQuery] DateTime? endDate
       )
        {
            var orders = await _repository.GetOrdersAsync(startDate, endDate);
            return Ok(orders);
        }
        [HttpGet("id")]
        public async Task<ActionResult<Order>> GetOrderByOrderId(int id)
        {
            var order = await _repository.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<Order>> GetOrderByUserId(int id)
        {
            var order = await _repository.GetOrderByUserIdAsync(id);
            if (order == null) return NotFound();
            return Ok(order);
        }

        [HttpPost]
        public async Task<IActionResult> PostOrder(CreateOrderRequest request)
        {
            var createOrder = _mapper.Map<Order>(request);
            await _repository.SaveOrderAsync(createOrder);
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var order = await _repository.GetOrderByIdAsync(id);
            if (order == null) return NotFound();
            await _repository.DeleteOrderAsync(id);
            return NoContent();
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOrder(int id, UpdateOrderRequest request)
        {
            var existingOrder = await _repository.GetOrderByIdAsync(id);
            if (existingOrder == null) return NotFound();

            var updateOrder = _mapper.Map<Order>(request);
            await _repository.UpdateOrderAsync(updateOrder);
            return NoContent();
        }
    }
}
