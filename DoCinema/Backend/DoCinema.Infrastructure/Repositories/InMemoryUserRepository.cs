using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DoCinema.Application.Interfaces;
using DoCinema.Domain.Entities;

namespace DoCinema.Infrastructure.Repositories
{
    public class InMemoryUserRepository : IUserRepository
    {
        private readonly List<User> _users = new();
        private int _nextId = 1;

        public InMemoryUserRepository()
        {
            SeedData();
        }

        private void SeedData()
        {
            var users = new[]
            {
                new User("admin", "admin@docinema.com", UserRole.Admin),
                new User("john_doe", "john@example.com", UserRole.User),
                new User("jane_smith", "jane@example.com", UserRole.User),
                new User("movie_lover", "lover@example.com", UserRole.User)
            };

            foreach (var user in users)
            {
                user.GetType().GetProperty("Id")?.SetValue(user, _nextId++);
                _users.Add(user);
            }
        }

        public Task<User> GetByIdAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            return Task.FromResult(user);
        }

        public Task<User> GetByUsernameAsync(string username)
        {
            var user = _users.FirstOrDefault(u =>
                u.Username.Equals(username, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user);
        }

        public Task<User?> GetByEmailAsync(string email)
        {
            var user = _users.FirstOrDefault(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase));
            return Task.FromResult(user);
        }

        public Task<User> AddAsync(User user)
        {
            user.GetType().GetProperty("Id")?.SetValue(user, _nextId++);
            _users.Add(user);
            return Task.FromResult(user);
        }

        public Task UpdateAsync(User user)
        {
            var existingUser = _users.FirstOrDefault(u => u.Id == user.Id);
            if (existingUser != null)
            {
                var index = _users.IndexOf(existingUser);
                _users[index] = user;
            }
            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var user = _users.FirstOrDefault(u => u.Id == id);
            if (user != null)
            {
                _users.Remove(user);
            }
            return Task.CompletedTask;
        }

        public Task<IEnumerable<User>> GetAllAsync()
        {
            return Task.FromResult<IEnumerable<User>>(_users);
        }
    }
}
