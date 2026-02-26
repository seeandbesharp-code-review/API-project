using AutoMapper;
using Dto;
using Repository;
using Repository.Models;

namespace Services
{
    public class OrderService : IOrderService
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IMapper _mapper;

        public OrderService(IOrderRepository orderRepository, IMapper mapper)
        {
            _mapper = mapper;
            _orderRepository = orderRepository;
        }

        public async Task<DtoOrder_Id_UserId_Date_Sum_OrderItems?> GetOrderById(int id)
        {
            Order order = await _orderRepository.GetOrderById(id);
            return _mapper.Map<Order, DtoOrder_Id_UserId_Date_Sum_OrderItems>(order);
        }

        public async Task<DtoOrder_Id_UserId_Date_Sum_OrderItems> AddNewOrder(DtoOrder_Id_UserId_Date_Sum_OrderItems order)
        {
            var mappedOrder = _mapper.Map<DtoOrder_Id_UserId_Date_Sum_OrderItems, Order>(order);
            Order result = await _orderRepository.AddNewOrder(mappedOrder);
            var dtoOrder = _mapper.Map<Order, DtoOrder_Id_UserId_Date_Sum_OrderItems>(result);
            return dtoOrder;
        }
    }
}