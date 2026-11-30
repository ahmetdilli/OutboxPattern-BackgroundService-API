using Mapster;
using Microsoft.AspNetCore.Mvc;
using OutboxPattern.Application.Interfaces;
using OutboxPattern.BackgroundService.Domain.Entities;
using OutboxPattern.BackgruondService.Application.Dtos;

namespace OutboxPattern.BackgroundService.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepository;

        public OrderController(IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        [HttpGet("all")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderRepository.GetAllOrders();

            return Ok(orders);
        }

        [HttpPost("add")]
        public async Task<IActionResult> AddOrder([FromBody] CreateOrderDto request)
        {
            try
            {
                var order = request.Adapt<Order>();

                await _orderRepository.AddOrder(order);

                return Ok("Sipariş başrıyla oluşturuldu!");
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
