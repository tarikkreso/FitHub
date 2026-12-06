using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using FitHub.Application.Modules.Auth.Commands.Login;

namespace FitHub.Application.Modules.Auth.Commands.Registration
{
    public sealed class RegistrationCommand : IRequest<LoginCommandDto>
    {
        public RegistrationCommandDto Dto { get; init; }

        public RegistrationCommand(RegistrationCommandDto dto)
        {
            Dto = dto;
        }
    }
}
