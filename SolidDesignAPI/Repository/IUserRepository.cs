using SolidDesignAPI.Models;

namespace SolidDesignAPI.Repository
{
    public interface IUserRepository
    {
        List<User> GetAll();
        User GetById(int id);
        void Add(User user);
    }
}
