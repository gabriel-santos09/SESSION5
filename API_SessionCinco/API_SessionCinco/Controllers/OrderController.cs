using API_SessionCinco.Data;
using API_SessionCinco.DTOs;
using API_SessionCinco.Models;
using Microsoft.AspNetCore.Mvc;

namespace API_SessionCinco.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class OrderController : ControllerBase
    {
        private dbSessionEntities db;

        public OrderController(dbSessionEntities _db)
        {
            db = _db;
        }

        [HttpGet]
        public IActionResult Get()
        {
            return Ok(db.Orders.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult GetOrder(int id)
        {
            var b = db.Orders.FirstOrDefault(i => i.OrderId == id);

            if (b == null)
            {
                return NotFound();
            }

            return Ok(b);
        }

        [HttpPost]
        public IActionResult Post([FromBody] Orderdto o)
        {
            var order = new Order()
            {
                OrderNumber = o.OrderNumber,
                CurrentStatus = "Placed"
            };

            db.Orders.Add(order);
            db.SaveChanges();

            var b = db.Orders.First(i => i.OrderNumber == order.OrderNumber);

            var orderH = new OrderStatusHistory()
            {
                Order = b,
                Status = "Placed",
                Timestamp = DateTime.Now
            };

            db.OrderStatusHistories.Add(orderH);
            db.SaveChanges();
            return Ok();
        }

        [HttpPost("{id}/advance")]
        public IActionResult PostAdvance(int id)
        {
           
            var b = db.Orders.FirstOrDefault(i => i.OrderId == id);

            string status = b.CurrentStatus;

            if (b == null)
            {
                return BadRequest();
            }

            if (status == "Placed")
            {
                b.CurrentStatus = "In Progress";
                status = "In Progress";
            }
            else if (status == "In Progress")
            {
                b.CurrentStatus = "In Transit";
                status = "In Transit";
            }
            else if (status == "In Transit")
            {
                b.CurrentStatus = "Delivered";
                status = "Delivered";
            }
            else
            {
                return BadRequest();
            }

            db.SaveChanges();

            var order = new OrderStatusHistory()
            {
                Order = b,
                Status = status,
                Timestamp = DateTime.Now
            };

            db.OrderStatusHistories.Add(order);
            db.SaveChanges();
            return Ok();
        }

        [HttpGet("{id}/list")]
        public IActionResult GetListOfStatusHistory(int id)
        {
            return Ok(db.OrderStatusHistories.Where(i => i.OrderId == id).ToList());
        }
    }
}
