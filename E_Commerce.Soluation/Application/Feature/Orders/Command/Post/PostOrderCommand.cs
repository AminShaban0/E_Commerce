using Infrastrucure.ResponseDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Orders.Command.Post
{
    public class PostOrderCommand :IRequest<ResponseViewModel<string>>
    {
        public int CustomerId { get; set; }
        public List<CreateOrder> ProductIds { get; set; }
    }
    public class CreateOrder
    {
        public int ProductId { get; set; }
        public int Stock { get; set; }
    }
}
