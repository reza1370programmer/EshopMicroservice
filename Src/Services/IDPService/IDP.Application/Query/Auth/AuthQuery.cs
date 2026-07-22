

using MediatR;

namespace IDP.Application.Query.Auth
{
    public record AuthQuery : IRequest<bool>
    {
        public required string MobileNumber { get; set; }
        public required int OtpCode { get; set; }
    }
}
