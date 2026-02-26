using Dto;
using Microsoft.AspNetCore.Mvc;
using Model;
using Services;

namespace Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;

        public OrderController(IOrderService orderService)
        {
            _orderService = orderService;
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<DtoOrder_Id_UserId_Date_Sum_OrderItems>> Get(int id)
        {
            DtoOrder_Id_UserId_Date_Sum_OrderItems order = await _orderService.GetOrderById(id);
            if (order != null)
            {
                return Ok(order);
            }
            return NoContent();
        }

        [HttpPost]
        public async Task<ActionResult<DtoOrder_Id_UserId_Date_Sum_OrderItems>> Post([FromBody] DtoOrder_Id_UserId_Date_Sum_OrderItems order)
        {
            DtoOrder_Id_UserId_Date_Sum_OrderItems result = await _orderService.AddNewOrder(order);
            if (result != null)
            {
                return CreatedAtAction(nameof(Get), new { id = result.OrderId }, result);
            }
            return BadRequest();
        }
    }
}