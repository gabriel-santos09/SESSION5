using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_SessionCinco.Models
{
    public class OrderModel
    {
        public int OrderId { get; set; }

        public string OrderNumber { get; set; }

        public string CurrentStatus { get; set; }

        public virtual ICollection<OrderStatusHistoryModel> OrderStatusHistories { get; set; } = new List<OrderStatusHistoryModel>();
    }
}
