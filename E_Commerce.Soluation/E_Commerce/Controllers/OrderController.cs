using Application.Feature.Customer.Command.Post;
using Application.Feature.Customer.Query.GetAll;
using Application.Feature.Orders.Command.Post;
using Application.Feature.Orders.Command.Put;
using Application.Feature.Orders.Query.GetById;
using Infrastrucure.ResponseDto;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OrderController : ControllerBase
    {
        IMediator _mediator;
        public OrderController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpPost]

        public async Task<ResponseViewModel<string>> Post([FromBody] PostOrderCommand dto)
        {
            return await _mediator.Send(dto);
        }
        [HttpGet("{id}")]

        public async Task<ResponseViewModel<GetOrderByIdDto>> GetAll(int id)
        {
            return await _mediator.Send(new GetOrderByIdQuery { Id = id});
        }
        [HttpPut("{id}")]

        public async Task<ResponseViewModel<string>> Put(int id)
        {
            return await _mediator.Send(new PutOrderCommand { Id = id});
        }
    }
}
