using SolidDesignAPI.Models;
using SolidDesignAPI.Repository;
using SolidDesignAPI.Extensions;

namespace SolidDesignAPI.Services
{
    public delegate void UserCreatedHandler(string message);// delegate rule define method that take string and return void

    public class UserService : IUserService
    {
        private readonly IUserRepository _repo;
        public event UserCreatedHandler OnUserCreated;

        public UserService(IUserRepository repo)
        {
            _repo = repo;
        }

        public List<User> GetUsers()
        {
            return _repo.GetAll();
        }

        public User GetUser(int id)
        {
            return _repo.GetById(id);
        }

        public void AddUser(User user)
        {
            if (!user.IsValid())
                throw new Exception("Invalid User");

            _repo.Add(user);

            // Event trigger
            OnUserCreated?.Invoke($"User Created: {user.Name}");
        }
    }
}