

using IDP.Domain.Entities;
using IDP.Domain.IRepository.Command;

namespace IDP.Infra.Repository
{
    public class UserRepository : IUserCommandRepository
    {
        public Task<bool> Delete(User entity)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> Insert(User user)
        {
            return true;
        }

        public Task<bool> Update(User entity)
        {
            throw new NotImplementedException();
        }
    }
}
