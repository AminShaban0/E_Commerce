using Infrastrucure.ResponseDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Orders.Command.Put
{
    public class PutOrderCommand :IRequest<ResponseViewModel<string>>
    {
        public int Id { get; set; }
    }
}
