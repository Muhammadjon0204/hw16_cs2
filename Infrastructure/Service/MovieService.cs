using System;
using System.Data;
using Domain;
using Infrastructure.Interface;
using Npgsql;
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
    public void GetMovieWithMaxDuration()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "select id, title, duration from movies where duration = (select max(duration) from movies)";
        var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            Console.WriteLine($"ID: {reader.GetInt32(0)}, Название: {reader.GetString(1)}, Продолжительность: {reader.GetInt32(2)} минут");
        }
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
                Duration = reader.GetInt32(4),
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
                Duration = reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            };
        }
    }

    public List<Movie> GetMoviesLongerThanAverage()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"
                SELECT *
                FROM movies
                WHERE duration > (SELECT AVG(duration) FROM movies)
                ORDER BY duration DESC";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var movies = new List<Movie>();
        while (reader.Read())
        {
            movies.Add(new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            });
        }
        return movies;
    }

    public List<Movie> GetMoviesByYears(List<int> years)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"
                SELECT *
                FROM movies
                WHERE year = ANY(@years)
                ORDER BY year, title";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@years", years.ToArray());

        using var reader = command.ExecuteReader();

        var movies = new List<Movie>();
        while (reader.Read())
        {
            movies.Add(new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetInt32(4),
                Genre = reader.GetString(5),
                Description = reader.GetString(6)
            });
        }
        return movies;
    }

    public List<Movie> GetMultipleMovies()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT m.title, count(*) from movies m join screens s on m.id = s.movie_id group by m.title having count(*) > 2";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var movies = new List<Movie>();
        while (reader.Read())
        {
            var movie = new Movie
            {
                Title = reader.GetString(0),
            };
            movies.Add(movie);
        }
        return movies;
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
        {
            var movie = new Movie
            {
                Id = reader.GetInt32(0),
                Title = reader.GetString(1),
                Director = reader.GetString(2),
                Year = reader.GetInt32(3),
                Duration = reader.GetInt32(4),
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
                Duration = reader.GetInt32(4),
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
        public List<Movie> GetAllMoviesWithDataSet()
    {
        var movies = new List<Movie>();
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT * FROM movies";
        var adapter = new NpgsqlDataAdapter(sql, connection);
        var dataSet = new DataSet();
        adapter.Fill(dataSet,"movies");
        var table = dataSet.Tables["movies"];
        foreach (DataRow row in table.Rows)
        {
            var movie = new Movie
            {
                Id = Convert.ToInt32(row["id"]),
                Title = row.Field<string>("title") ?? string.Empty,
                Director = row.Field<string>("director") ?? string.Empty,
                Year = Convert.ToInt32(row["year"]),
                Duration = Convert.ToInt32(row["duration"]),
                Genre = row.Field<string>("genre") ?? string.Empty,
                Description = row.Field<string>("description") ?? string.Empty
            };
            movies.Add(movie);
        }
        return movies;
    }

}

