

using Auth;
using IDP.Application.Query.Auth;
using MediatR;

namespace IDP.Application.Handler.Query
{
    public class AuthHandler : IRequestHandler<AuthQuery, bool>
    {
        public IJwtHandler _jwtHandler { get; set; }

        public AuthHandler(IJwtHandler jwtHandler)
        {
            _jwtHandler = jwtHandler;
        }

        public async Task<bool> Handle(AuthQuery request, CancellationToken cancellationToken)
        {
            var res = _jwtHandler.Create(34);
            return true;
        }
    }
}
