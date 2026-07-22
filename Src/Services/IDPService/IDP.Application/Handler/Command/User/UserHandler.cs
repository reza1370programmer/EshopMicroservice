

using IDP.Application.Command.User;
using IDP.Domain.IRepository.Command;
using MediatR;

namespace IDP.Application.Handler.Command.User
{
    public class UserHandler : IRequestHandler<UserCommand, bool>
    {
        private readonly IUserCommandRepository _userRepository;

        public UserHandler(IUserCommandRepository userRepository)
        {
            _userRepository = userRepository;
        }

        public async Task<bool> Handle(UserCommand request, CancellationToken cancellationToken)
        {
            //var res = await _userRepository.Insert(new Domain.Entities.User() { FullName="reza setareh",CodeNumber="12345"});
            return true;
        }
    }
}
