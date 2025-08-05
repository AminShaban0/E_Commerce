using Domain.Utilities.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Models
{
    public class Order : BaseEntity
    {
        
        public int CustomerId { get; set; }
        public Customer Customer { get; set; } 
        public DateTime OrderDate { get; set; }
        public Status Status { get; set; } 
        public double TotalPrice { get; set; }

        public ICollection<OrderProduct> Products { get; set; } = new HashSet<OrderProduct>();
    }
}
