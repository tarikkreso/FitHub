using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Queries.GetById
{
    public class GetOrderByIdQueryDto
    {
        public int OrderID { get; set; }
        public int UserID { get; set; }
        public DateTime CreatedAtUtc { get; set; }
        public int CenterID { get; set; }
        public float Total { get; set; }
        public string? Status { get; set; }
    }
}
