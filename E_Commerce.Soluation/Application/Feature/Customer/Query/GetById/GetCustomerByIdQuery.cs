using Infrastrucure.ResponseDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Query.GetById
{
    public class GetCustomerByIdQuery :IRequest<ResponseViewModel<GetCustomerByIdDto>>
    {
        public int Id { get; set; }
    }
}
