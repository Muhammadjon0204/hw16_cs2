using System;
using Domain;
using Infrastructure.Interface;

namespace Infrastructure.Service;
public class ScreeningService : IScreeningService
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    public void AddScreening(Screening screening)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"INSERT INTO screenings (movie_id, theater_id, screening_time, ticket_price, screening_room, available_seats) " +
                  $"VALUES ({screening.MovieId}, {screening.TheaterId}, '{screening.ScreeningTime:yyyy-MM-dd HH:mm:ss}', {screening.TicketPrice}, '{screening.ScreeningRoom}', {screening.AvailableSeats})";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public void DeleteScreening(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"DELETE FROM screenings WHERE id = {id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public List<Screening> GetAllScreenings()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.screening_room, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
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
                ScreeningRoom = reader.GetString(5),
                AvailableSeats = reader.GetInt32(6),
                MovieTitle = reader.GetString(7),
                TheaterName = reader.GetString(8)
            });
        }
        return screenings;
    }

    public List<Screening> GetFirstFiveScreenings()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.screening_room, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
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
                ScreeningRoom = reader.GetString(5),
                AvailableSeats = reader.GetInt32(6),
                MovieTitle = reader.GetString(7),
                TheaterName = reader.GetString(8)
            });
        }
        return screenings;
    }

    public Screening GetScreeningById(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.screening_room, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
                  "FROM screenings s " +
                  "JOIN movies m ON s.movie_id = m.id " +
                  "JOIN theaters t ON s.theater_id = t.id " +
                  $"WHERE s.id = {id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Screening
            {
                Id = reader.GetInt32(0),
                MovieId = reader.GetInt32(1),
                TheaterId = reader.GetInt32(2),
                ScreeningTime = reader.GetDateTime(3),
                TicketPrice = reader.GetDecimal(4),
                ScreeningRoom = reader.GetString(5),
                AvailableSeats = reader.GetInt32(6),
                MovieTitle = reader.GetString(7),
                TheaterName = reader.GetString(8)
            };
        }
        throw new ArgumentException("Screening not found");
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
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.screening_room, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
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
                ScreeningRoom = reader.GetString(5),
                AvailableSeats = reader.GetInt32(6),
                MovieTitle = reader.GetString(7),
                TheaterName = reader.GetString(8)
            });
        }
        return screenings;
    }

    public List<Screening> GetScreeningsWithMovieAndTheater()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"SELECT s.id, s.movie_id, s.theater_id, s.screening_time, s.ticket_price, s.screening_room, s.available_seats, m.title AS movie_title, t.name AS theater_name " +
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
                ScreeningRoom = reader.GetString(5),
                AvailableSeats = reader.GetInt32(6),
                MovieTitle = reader.GetString(7),
                TheaterName = reader.GetString(8)
            });
        }
        return screenings;
    }

    public void UpdateScreening(Screening screening)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"UPDATE screenings SET movie_id = @movie_id, theater_id = @theater_id, screening_time = @screening_time, ticket_price = @ticket_price, screening_room = @screening_room, available_seats = @available_seats WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", screening.Id);
        command.Parameters.AddWithValue("@movie_id", screening.MovieId);
        command.Parameters.AddWithValue("@theater_id", screening.TheaterId);
        command.Parameters.AddWithValue("@screening_time", screening.ScreeningTime);
        command.Parameters.AddWithValue("@ticket_price", screening.TicketPrice);
        command.Parameters.AddWithValue("@screening_room", screening.ScreeningRoom);
        command.Parameters.AddWithValue("@available_seats", screening.AvailableSeats);
        command.ExecuteNonQuery();
    }

}