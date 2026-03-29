using System.Collections.Generic;

namespace ConsoleApp1.Models
{
    public class User
    {
        public int Id { get; set; }

        // Ім'я
        public string Name { get; set; } = string.Empty;

        // Логін
        public string Login { get; set; } = string.Empty;

        // Пароль (демо)
        public string Password { get; set; } = string.Empty;

        public List<Movie> Movies { get; set; } = new();
    }
}
