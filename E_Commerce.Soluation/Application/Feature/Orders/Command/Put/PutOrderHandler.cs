using Domain.Models;
using Domain.Utilities.Enums;
using Infrastrucure.ResponseDto;
using Infrastrucure.UnitOfWork;
using MediatR;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Feature.Orders.Command.Put
{
    public class PutOrderHandler : IRequestHandler<PutOrderCommand, ResponseViewModel<string>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public PutOrderHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }
        public async Task<ResponseViewModel<string>> Handle(PutOrderCommand request, CancellationToken cancellationToken)
        {
            var order = _unitOfWork.Repository<Order>().Get(x => x.Id == request.Id).Include(x => x.Customer).Include(x => x.Products).ThenInclude(x=>x.Product).FirstOrDefault();

            if (order == null)
            {
                return new FailureResponseViewModel<string>(StatusEnum.NotFound, "Order not found");
            }

            if (order.Status == Status.Delivered)
            {
                return new FailureResponseViewModel<string>(StatusEnum.Failed, "Order already delivered");
            }

            foreach (var orderProduct in order.Products)
            {
                var product = orderProduct.Product;

                if (product.Stock < orderProduct.ProductCount)
                {
                    return new FailureResponseViewModel<string>(StatusEnum.Failed, $"Insufficient stock for product: {product.Name}");
                }

                product.Stock -= orderProduct.ProductCount;
                _unitOfWork.Repository<Product>().Update(product);
            }
            order.Status = Status.Delivered;
            _unitOfWork.Repository<Order>().Update(order);
            await _unitOfWork.CompleteAsync();

                return new SucessResponseViewModel<string>(
                    data: $"Order #{order.Id} delivered successfully",
                    message: "Order status updated and stock adjusted"
                );
            throw new NotImplementedException();
        }
    }
}
