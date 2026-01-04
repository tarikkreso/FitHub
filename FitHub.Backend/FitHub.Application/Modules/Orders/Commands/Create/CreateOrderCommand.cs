using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.Orders.Commands.Create
{
    public class CreateOrderCommand : IRequest<int>
    {
        public int UserID { get; set; }
        public DateTime CreatedAtUtc { get; set; } = DateTime.UtcNow;
        public int CenterID { get; set; }
        public string? Status { get; set; }
        public List<CreateOrderItemCommand> OrderItems { get; set; }


    }

    public class CreateOrderItemCommand
    {
        public int FitnessPlanID { get; set; }
        public int Quantity { get; set; }
    }
}
