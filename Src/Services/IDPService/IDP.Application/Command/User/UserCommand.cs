

using MediatR;
using System.ComponentModel.DataAnnotations;

namespace IDP.Application.Command.User
{
    public record UserCommand : IRequest<bool>
    {
        [Required(ErrorMessage = "آقا این داده الزامی است")]
        [MinLength(4)]
        public required string FullName { get; set; }
        public required string CodeNumber { get; set; }
    }
}
