using Infrastrucure.ResponseDto;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Customer.Command.Post
{
    public class PostCustomerCommand :IRequest<ResponseViewModel<string>>
    {
        public string Name { get; set; }
        public string Email { get; set; }
        public string ? Phone { get; set; }
    }
}
