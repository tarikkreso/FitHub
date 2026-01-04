using FitHub.Domain.Entities.Store;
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
        public List<UpdateOrderItemCommand> OrderItems { get; set; } = [];
    }

    public class UpdateOrderItemCommand
    {
        public int OrderItemID { get; set; }
        public int? FitnessPlanID { get; set; }
        public int? Quantity { get; set; }
    }

 }
