using Infrastrucure.ResponseDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Orders.Query.GetById
{
    public class GetOrderByIdQuery :IRequest<ResponseViewModel<GetOrderByIdDto>>
    {
        public int Id { get; set; }
    }
}
