using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FitHub.Application.Modules.AIChat.Commands
{
    public class SendMessageCommand : IRequest<SendMessageResponse>
    {
        public string Message { get; set; }
    }
}
