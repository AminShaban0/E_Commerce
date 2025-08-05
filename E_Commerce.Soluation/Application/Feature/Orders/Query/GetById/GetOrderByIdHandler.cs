using Domain.Models;
using Domain.Utilities.Enums;
using Infrastrucure.ResponseDto;
using Infrastrucure.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Collections.Immutable;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Orders.Query.GetById
{
    public class GetOrderByIdHandler : IRequestHandler<GetOrderByIdQuery, ResponseViewModel<GetOrderByIdDto>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetOrderByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel<GetOrderByIdDto>> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var order = _unitOfWork.Repository<Order>().Get(x=>x.Id == request.Id).Include(x=>x.Customer).Include(x=>x.Products).FirstOrDefault();
            if (order == null)
            {
                return new FailureResponseViewModel<GetOrderByIdDto>(
                    StatusEnum.NotFound,
                    "Order not found"
                );
            }
            var dto = new GetOrderByIdDto
            {
                OrderId = order.Id,
                CustomerName = order.Customer?.Name,
                Status = order.Status.ToString(),
                ProductCount = order.Products?.Sum(p => p.ProductCount) ?? 0
            };

            return new SucessResponseViewModel<GetOrderByIdDto>(dto, "Order details retrieved successfully");


        }
    }
}
