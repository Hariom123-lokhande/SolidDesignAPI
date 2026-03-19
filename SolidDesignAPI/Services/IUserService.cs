using SolidDesignAPI.Models;

namespace SolidDesignAPI.Services
{
    public interface IUserService
    {
        List<User> GetUsers();
        User GetUser(int id);
        void AddUser(User user);
    }
}
