

using MediatR;

namespace IDP.Application.Command.Auth
{
    public class AuthCommand:IRequest<bool>
    {
        public required string MobileNumber { get; set; }
    }
}
