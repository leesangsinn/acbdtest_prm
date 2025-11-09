using BusinessObject.Models;
using DataAccess.DTO.OrderDetails;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Orders
{
    public class CreateOrderRequest
    {
        public int MemberId { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public decimal? Freight { get; set; }

        //public virtual AspNetUser Member { get; set; } = null!;
        public virtual ICollection<CreateOrderDetailRequest>? OrderDetails { get; set; }

    }
}
