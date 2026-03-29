using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1.Services
{
    public class UserService
    {
        private readonly ShelterContext _db;
        public UserService(ShelterContext db) => _db = db;

        public User AddUser(string name, string login, string password)
        {
            if (string.IsNullOrWhiteSpace(login))
                throw new ArgumentException("login required", nameof(login));

            // uniqueness checks
            if (_db.Users.Any(u => u.Login == login))
                throw new InvalidOperationException("login already exists");

            var u = new User { Name = name, Login = login, Password = password };
            _db.Users.Add(u);
            _db.SaveChanges();
            return u;
        }

        public User? Authenticate(string login, string password)
        {
            return _db.Users.Include(u => u.Movies).FirstOrDefault(u => u.Login == login && u.Password == password);
        }

        public IEnumerable<User> GetAll() => _db.Users.AsNoTracking().ToList();
    }
}
