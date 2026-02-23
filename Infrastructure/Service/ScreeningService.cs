using System;
using Domain;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;
public class ScreeningService : IScreeningService
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    public void AddScreening(Screening screening)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"INSERT INTO screenings (movie_id, theater_id, screening_time, ticket_price, available_seats) " +
                  $"VALUES (@movie_id, @theater_id, @screening_time, @ticket_price, @available_seats)";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@movie_id", screening.MovieId);
        command.Parameters.AddWithValue("@theater_id", screening.TheaterId);
        command.Parameters.AddWithValue("@screening_time", screening.ScreeningTime);
        command.Parameters.AddWithValue("@ticket_price", screening.TicketPrice);
        command.Parameters.AddWithValue("@available_seats", screening.AvailableSeats);
        command.ExecuteNonQuery();
    }

    public void DeleteScreening(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"DELETE FROM screenings WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public Dictionary<string, decimal> GetTotalTicketSalesByMovie()
{
    using var connection = new Npgsql.NpgsqlConnection(connectionString);
    connection.Open();
    
    var sql = @"
        SELECT 
            m.title,
            COALESCE(SUM(t.price), 0) as total_sales
        FROM movies m
        LEFT JOIN screenings s ON m.id = s.movie_id
        LEFT JOIN tickets t ON s.id = t.screening_id
        GROUP BY m.id, m.title
        ORDER BY total_sales DESC";
    
    using var command = new Npgsql.NpgsqlCommand(sql, connection);
    using var reader = command.ExecuteReader();
    
    var result = new Dictionary<string, decimal>();
    
    while (reader.Read())
    {
        string movieTitle = reader.GetString(0);
        decimal totalSales = reader.GetDecimal(1);
        result.Add(movieTitle, totalSales);
    }
    
    return result;
}
        public List<Screening> GetScreeningsAboveAveragePrice()
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            
            var sql = @"
                SELECT s.*, m.title as movie_title, t.name as theater_name
                FROM screenings s
                JOIN movies m ON s.movie_id = m.id
                JOIN theaters t ON s.theater_id = t.id
                WHERE s.ticket_price > (SELECT AVG(ticket_price) FROM screenings)
                ORDER BY s.ticket_price DESC";
            
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            
            var screenings = new List<Screening>();
            while (reader.Read())
            {
                screenings.Add(new Screening
                {
                    Id = reader.GetInt32(0),
                    MovieId = reader.GetInt32(1),
                    TheaterId = reader.GetInt32(2),
                    ScreeningTime = reader.GetDateTime(3),
                    TicketPrice = reader.GetDecimal(4),
                    AvailableSeats = reader.GetInt32(5),
                    MovieTitle = reader.GetString(6),
                    TheaterName = reader.GetString(7)
                });
            }
            return screenings;
        }

        public List<(string TheaterName, decimal AvgPrice)> GetAveragePriceByTheater()
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            
            var sql = @"
                SELECT t.name, COALESCE(AVG(s.ticket_price), 0) as avg_price
                FROM theaters t
                LEFT JOIN screenings s ON t.id = s.theater_id
                GROUP BY t.id, t.name
                ORDER BY avg_price DESC";
            
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            
            var result = new List<(string, decimal)>();
            while (reader.Read())
            {
                result.Add((reader.GetString(0), reader.GetDecimal(1)));
            }
            return result;
        }

        public List<(string TheaterName, int SessionsCount)> GetSessionsCountByTheater()
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            
            var sql = @"
                SELECT t.name, COUNT(s.id) as sessions_count
                FROM theaters t
                LEFT JOIN screenings s ON t.id = s.theater_id
                GROUP BY t.id, t.name
                ORDER BY sessions_count DESC";
            
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            
            var result = new List<(string, int)>();
            while (reader.Read())
            {
                result.Add((reader.GetString(0), reader.GetInt32(1)));
            }
            return result;
        }

        public List<string> GetTheatersWithoutSessionsNext7Days()
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            
            var sql = @"
                SELECT name
                FROM theaters
                WHERE id NOT IN (
                    SELECT DISTINCT theater_id
                    FROM screenings
                    WHERE screening_time BETWEEN CURRENT_DATE AND CURRENT_DATE + INTERVAL '7 days'
                )";
            
            using var command = new NpgsqlCommand(sql, connection);
            using var reader = command.ExecuteReader();
            
            var theaters = new List<string>();
            while (reader.Read())
            {
                theaters.Add(reader.GetString(0));
            }
            return theaters;
        }

        public List<Screening> GetScreeningsWithFreeSeatsMoreThan(int minFreeSeats)
        {
            using var connection = new NpgsqlConnection(connectionString);
            connection.Open();
            
            var sql = @"
                SELECT s.*, m.title as movie_title, t.name as theater_name
                FROM screenings s
                JOIN movies m ON s.movie_id = m.id
                JOIN theaters t ON s.theater_id = t.id
                WHERE s.available_seats > @minFreeSeats
                ORDER BY s.available_seats DESC";
            
            using var command = new NpgsqlCommand(sql, connection);
            command.Parameters.AddWithValue("@minFreeSeats", minFreeSeats);
            
            using var reader = command.ExecuteReader();
            
            var screenings = new List<Screening>();
            while (reader.Read())
            {
                screenings.Add(new Screening
                {
                    Id = reader.GetInt32(0),
                    MovieId = reader.GetInt32(1),
                    TheaterId = reader.GetInt32(2),
                    ScreeningTime = reader.GetDateTime(3),
                    TicketPrice = reader.GetDecimal(4),
                    AvailableSeats = reader.GetInt32(5),
                    MovieTitle = reader.GetString(6),
                    TheaterName = reader.GetString(7)
                });
            }
            return screenings;
        }
    public List<Screening> GetAllScreenings()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "JOIN theaters t ON s.theater_id = t.id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var screenings = new List<Screening>();
        while (reader.Read())
        {
            screenings.Add(new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5),
                MovieTitle = reader.GetString(6),
                TheaterName = reader.GetString(7)
            });
        }
        return screenings;
    }

    public List<Screening> GetFirstFiveScreenings()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "JOIN theaters t ON s.theater_id = t.id " +
                  "ORDER BY s.screening_time ASC " +
                  "LIMIT 5";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var screenings = new List<Screening>();
        while (reader.Read())
        {
            screenings.Add(new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5),
                MovieTitle = reader.GetString(6),
                TheaterName = reader.GetString(7)
            });
        }
        return screenings;
    }

    public Screening GetScreeningById(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "JOIN theaters t ON s.theater_id = t.id " +
                  $"WHERE s.id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        using var reader = command.ExecuteReader();
            return new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5),
                MovieTitle = reader.GetString(6),
                TheaterName = reader.GetString(7)
            };
}
    

    public Dictionary<string, int> GetScreeningCountPerMovie()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT m.title, COUNT(*) AS screening_count " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "GROUP BY m.title";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var result = new Dictionary<string, int>();
        while (reader.Read())
        {
            result.Add(reader.GetString(0), reader.GetInt32(1));
        }
        return result;
    }

    public List<Screening> GetScreeningsSortedByTime()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "JOIN theaters t ON s.theater_id = t.id " +
                  "ORDER BY s.screening_time ASC";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var screenings = new List<Screening>();
        while (reader.Read())
        {
            screenings.Add(new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5),
                MovieTitle = reader.GetString(6),
                TheaterName = reader.GetString(7)
            });
        }
        return screenings;
    }

    public List<Screening> GetScreeningsWithMovieAndTheater()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "JOIN theaters t ON s.theater_id = t.id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var screenings = new List<Screening>();
        while (reader.Read())
        {
            screenings.Add(new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                AvailableSeats = reader.GetInt32(5),
                MovieTitle = reader.GetString(6),
                TheaterName = reader.GetString(7)
            });
        }
        return screenings;
    }

    public void UpdateScreening(Screening screening)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"UPDATE screenings SET movie_id = @movie_id, theater_id = @theater_id, screening_time = @screening_time, ticket_price = @ticket_price, available_seats = @available_seats WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", screening.Id);
        command.Parameters.AddWithValue("@movie_id", screening.MovieId);
        command.Parameters.AddWithValue("@theater_id", screening.TheaterId);
        command.Parameters.AddWithValue("@screening_time", screening.ScreeningTime);
        command.Parameters.AddWithValue("@ticket_price", screening.TicketPrice);
        command.Parameters.AddWithValue("@available_seats", screening.AvailableSeats);
        command.ExecuteNonQuery();
    }

}