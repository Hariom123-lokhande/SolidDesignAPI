using SolidDesignAPI.Models;
using System.Linq;

namespace SolidDesignAPI.Repository
{
    public class UserRepository : IUserRepository
    {
        private static List<User> users = new List<User>();

        public List<User> GetAll()
        {
            return users;
        }

        public User GetById(int id)
        {
            return users.FirstOrDefault(x => x.Id == id);
        }

        public void Add(User user)
        {
            users.Add(user);
        }
    }
}