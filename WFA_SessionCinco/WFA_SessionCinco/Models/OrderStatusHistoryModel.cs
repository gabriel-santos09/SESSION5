using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace WFA_SessionCinco.Models
{
    public class OrderStatusHistoryModel
    {
        public int HistoryId { get; set; }

        public int OrderId { get; set; }

        public string Status { get; set; }

        public DateTime? Timestamp { get; set; }

        public virtual OrderModel Order { get; set; }
    }
}
