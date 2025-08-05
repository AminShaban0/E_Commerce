using Application.Feature.Customer.Command.Post;
using Application.Feature.Customer.Query.GetAll;
using Application.Feature.Customer.Query.GetById;
using Domain.Utilities.Enums;
using Infrastrucure.ResponseDto;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CustomerController : ControllerBase
    {
        IMediator _mediator;
        public CustomerController(IMediator mediator)
        {
            _mediator = mediator;
        }
        [HttpGet]

        public async Task<ResponseViewModel<List<GetAllCustomerDto>>> GetAll()
        {
            return await _mediator.Send(new GetAllCustomerQuery());
        }
        [HttpPost]

        public async Task<ResponseViewModel<string>> Post( [FromBody]PostCustomerCommand dto)
        {
            return await _mediator.Send(dto);
        }
        [HttpGet("{id}")]
        public async Task<ResponseViewModel<GetCustomerByIdDto>> GetById(int id)
        {
            return await _mediator.Send(new GetCustomerByIdQuery { Id = id});

        }
    }
}
