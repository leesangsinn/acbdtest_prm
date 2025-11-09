using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccess.DTO.Orders
{
    public class UpdateOrderRequest
    {
        public int OrderId { get; set; }
        public int MemberId { get; set; }
        public DateTime? OrderDate { get; set; }
        public DateTime? RequiredDate { get; set; }
        public DateTime? ShippedDate { get; set; }
        public decimal? Freight { get; set; }
        public virtual ICollection<UpdateOrderRequest> OrderDetails { get; set; }
    }
}
