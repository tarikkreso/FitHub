using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Update
{
    public class UpdateOrderCommand : IRequest
    {
        public int OrderID { get; set; }
        public float? Total { get; set; }
        public string? Status { get; set; }
        public int? UserID { get; set; }
    }
}
