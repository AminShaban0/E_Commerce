using Infrastrucure.ResponseDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Query.GetAll
{
    public class GetAllCustomerQuery :IRequest<ResponseViewModel<List<GetAllCustomerDto>>>
    {
    }
}
