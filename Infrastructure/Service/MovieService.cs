using System;
using Domain;
using Infrastructure.Interface;
namespace Infrastructure.Service;

public class MovieService : IMovie
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    
    public void AddMovie(Movie movie)
    {
      using var connection = new Npgsql.NpgsqlConnection(connectionString);
      connection.Open();
      var sql = $"INSERT INTO movies (title, director,year,duration,genre,description) VALUES (@title, @director, @year,@duration,@genre,@description)";

      using var command = new Npgsql.NpgsqlCommand(sql, connection);
      command.Parameters.AddWithValue("@title", movie.Title);
      command.Parameters.AddWithValue("@director", movie.Director);
      command.Parameters.AddWithValue("@year", movie.Year);
      command.Parameters.AddWithValue("@duration", movie.Duration);
      command.Parameters.AddWithValue("@genre", movie.Genre);
      command.Parameters.AddWithValue("@description", movie.Description);
      command.ExecuteNonQuery();

    }

    public void DeleteMovie(int id)
    {
      using var connection = new Npgsql.NpgsqlConnection(connectionString);
      connection.Open();
        var sql = $"DELETE FROM movies WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public List<Movie> GetAllMovies()
    {
        var movies = new List<Movie>();
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT * FROM movies";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var movie = new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration=reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
            movies.Add(movie);
        }
        return movies;
    }

    public Movie GetMovieById(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT * FROM movies WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
        {
            return new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration=reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
        }
    }

    public List<Movie> GetMoviesByGenre(string genre)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT * FROM movies WHERE genre = @genre";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@genre", genre);
        using var reader = command.ExecuteReader();
        var movies = new List<Movie>();
        while (reader.Read())
        {         var movie = new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration=reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
            movies.Add(movie);
        }
        return movies;
    }

    public List<Movie> GetMoviesSortedByYearDescending()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT * FROM movies ORDER BY year DESC";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var movies = new List<Movie>();
        while (reader.Read())
        {
            var movie = new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration=reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
            movies.Add(movie);
        }
        return movies;
    }

    public List<string> GetUniqueDirectors()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT DISTINCT director FROM movies";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var directors = new List<string>();
        while (reader.Read())
        {
            directors.Add(reader.GetString(0));
        }
        return directors;
    }

    public void UpdateMovie(Movie movie)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"UPDATE movies SET title = @title, director = @director, year = @year, duration=@duration, genre = @genre, description = @description WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@title", movie.Title);
        command.Parameters.AddWithValue("@director", movie.Director);
        command.Parameters.AddWithValue("@year", movie.Year);
        command.Parameters.AddWithValue("@duration", movie.Duration);
        command.Parameters.AddWithValue("@genre", movie.Genre);
        command.Parameters.AddWithValue("@description", movie.Description);
        command.Parameters.AddWithValue("@id", movie.Id);
        command.ExecuteNonQuery();
    }
}

