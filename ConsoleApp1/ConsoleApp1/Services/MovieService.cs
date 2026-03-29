using System.Collections.Generic;
using System.Linq;
using ConsoleApp1.Data;
using ConsoleApp1.Models;
using Dapper;
using Microsoft.Data.Sqlite;

namespace ConsoleApp1.Services
{
    public class MovieService
    {
        private readonly ShelterContext _db;
        private readonly string _connString = "Data Source=shelter.db";
        public MovieService(ShelterContext db) => _db = db;

        public Movie AddMovie(int userId, string title, int year, string? description)
        {
            var movie = new Movie { UserId = userId, Title = title, Year = year, Description = description };
            _db.Movies.Add(movie);
            _db.SaveChanges();
            return movie;
        }

        public bool DeleteMovie(int userId, int movieId)
        {
            var m = _db.Movies.Find(movieId);
            if (m == null) return false;
            if (m.UserId != userId) return false; // only owner can delete
            _db.Movies.Remove(m);
            _db.SaveChanges();
            return true;
        }

        public IEnumerable<Movie> GetMoviesByUser(int userId)
        {
            return _db.Movies.Where(m => m.UserId == userId).ToList();
        }

        // Use Dapper to get all movies with author username
        public IEnumerable<dynamic> GetAllWithAuthors()
        {
            using var conn = new SqliteConnection(_connString);
            conn.Open();
            var sql = @"SELECT m.Id, m.Title, m.Year, m.Description, m.AddedAt, u.Id as UserId, u.Username as Username
                        FROM Movies m
                        JOIN Users u ON m.UserId = u.Id";
            var res = conn.Query(sql);
            return res;
        }
    }
}
