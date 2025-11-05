using Triumph.Models;

namespace Triumph
{
    public interface IUserRepository
    {
        UserDTO GetUser(UserModel userModel);
    }
}
