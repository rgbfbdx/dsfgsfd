using System;
using System.Linq;
using System.Threading.Tasks;
using ConsoleApp1.Data;
using ConsoleApp1.Models;
using ConsoleApp1.Services;
using Microsoft.EntityFrameworkCore;

namespace ConsoleApp1
{
    internal class Program
    {
        static async Task Main()
        {
            using var db = new ShelterContext();
            db.Database.EnsureCreated();

            var userService = new UserService(db);

            while (true)
            {
                Console.WriteLine("\nMovies App Menu:");
                Console.WriteLine("1. Register user");
                Console.WriteLine("2. List users");
                Console.WriteLine("3. Add title");
                Console.WriteLine("4. List titles");
                Console.WriteLine("5. Exit");
                Console.Write("Select: ");
                var input = Console.ReadLine();
                if (input == "5") break;

                switch (input)
                {
                    case "1": Register(userService); break;
                    case "2": ListUsers(db); break;
                    case "3": AddTitle(db); break;
                    case "4": ListTitles(db); break;
                    default: Console.WriteLine("Unknown"); break;
                }
            }
        }

        static void Register(UserService svc)
        {
            Console.Write("Name: ");
            var name = Console.ReadLine() ?? string.Empty;
            Console.Write("Login: ");
            var login = Console.ReadLine() ?? string.Empty;
            Console.Write("Password: ");
            var pass = Console.ReadLine() ?? string.Empty;
            try
            {
                var u = svc.AddUser(name, login, pass);
                Console.WriteLine($"Registered user id={u.Id}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }

        static void ListUsers(ShelterContext db)
        {
            var users = db.Users.AsNoTracking().ToList();
            foreach (var u in users)
                Console.WriteLine($"Id={u.Id}, Name={u.Name}, Login={u.Login}");
        }

        static void AddTitle(ShelterContext db)
        {
            Console.Write("Title name: ");
            var name = Console.ReadLine() ?? string.Empty;
            Console.Write("Duration minutes: ");
            var duration = int.TryParse(Console.ReadLine(), out var d) ? d : 0;
            if (string.IsNullOrWhiteSpace(name) || duration <= 0)
            {
                Console.WriteLine("Invalid input");
                return;
            }
            var t = new Title { Name = name, Duration = duration };
            db.Add(t);
            db.SaveChanges();
            Console.WriteLine($"Added title id={t.Id}");
        }

        static void ListTitles(ShelterContext db)
        {
            var titles = db.Set<Title>().AsNoTracking().ToList();
            foreach (var t in titles)
                Console.WriteLine($"Id={t.Id}, Name={t.Name}, Duration={t.Duration}");
        }
    }
}
