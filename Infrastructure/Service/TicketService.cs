using System;
using Domain;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class TicketService : ITicketService
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    public void AddTicket(Ticket ticket)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"INSERT INTO tickets (screening_id, customer_name, seat_number, price) VALUES (@screening_id, @customer_name, @seat_number, @price)";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@screening_id", ticket.ScreeningId);
        command.Parameters.AddWithValue("@customer_name", ticket.CustomerName);
        command.Parameters.AddWithValue("@seat_number", ticket.SeatNumber);
        command.Parameters.AddWithValue("@price", ticket.Price);
        command.ExecuteNonQuery();
    }

    public bool BuyTicket(int screeningId, string customerName, string seatNumber)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT available_seats FROM screenings WHERE id = @screeningId";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@screeningId", screeningId);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            int availableSeats = reader.GetInt32(0);
            if (availableSeats > 0)
            {
                reader.Close();
                var updateSql = $"UPDATE screenings SET available_seats = available_seats - 1 WHERE id = @screeningId";
                using var updateCommand = new Npgsql.NpgsqlCommand(updateSql, connection);
                updateCommand.Parameters.AddWithValue("@screeningId", screeningId);
                updateCommand.ExecuteNonQuery();

                var insertSql = $"INSERT INTO tickets (screening_id, customer_name, seat_number, price) VALUES ({screeningId}, '{customerName}', '{seatNumber}', (SELECT ticket_price FROM screenings WHERE id = {screeningId}))";
                using var insertCommand = new Npgsql.NpgsqlCommand(insertSql, connection);
                insertCommand.ExecuteNonQuery();

                return true;
            }
        }
        reader.Close();
        return false;
    }

    public void DeleteTicket(int id)
    {

        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"DELETE FROM tickets WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue(@"id", id);
        command.ExecuteNonQuery();
    }

    public List<Ticket> GetAllTickets()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var tickets = new List<Ticket>();
        while (reader.Read())
        {
            tickets.Add(new Ticket
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.GetString(3),
                Price = reader.GetDecimal(4),
                ScreeningTime = reader.GetDateTime(5)
            });
        }
        return tickets;
    }

    public Dictionary<string, int> GetSoldTicketsCountPerMovie()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = @"
        SELECT m.title, COUNT(*) as sold_count 
        FROM tickets t 
        JOIN screenings s ON t.screening_id = s.id
        JOIN movies m ON s.movie_id = m.id
        GROUP BY m.title";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        var result = new Dictionary<string, int>();
        while (reader.Read())
        {
            result[reader.GetString(0)] = reader.GetInt32(1);
        }
        return result;
    }

    public Ticket GetTicketById(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id WHERE t.id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue(@"id", id);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new Ticket
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.GetString(3),
                Price = reader.GetDecimal(4),
                ScreeningTime = reader.GetDateTime(5)
            };
        }
        return null!;
    }

    public List<Ticket> GetTicketsByMovie(int movieId)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id WHERE s.movie_id = @movieId";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue(@"movieId", movieId);
        using var reader = command.ExecuteReader();
        var tickets = new List<Ticket>();
        while (reader.Read())
        {
            tickets.Add(new Ticket
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.GetString(3),
                Price = reader.GetDecimal(4),
                ScreeningTime = reader.GetDateTime(5)
            });
        }
        return tickets;
    }

    public List<Ticket> GetTicketsByTheater(int theaterId)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price,  s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id WHERE s.theater_id = @theaterId";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@theaterId", theaterId);
        using var reader = command.ExecuteReader();
        var tickets = new List<Ticket>();
        while (reader.Read())
        {
            tickets.Add(new Ticket
            {
                Id = reader.GetInt32(0),
                ScreeningId = reader.GetInt32(1),
                CustomerName = reader.GetString(2),
                SeatNumber = reader.GetString(3),
                Price = reader.GetDecimal(4),
                ScreeningTime = reader.GetDateTime(5)
            });
        }
        return tickets;
    }

    public List<(int ScreeningId, string MovieTitle, int TicketsSold)> GetTicketsCountByScreening()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"
                SELECT 
                    s.id,
                    m.title,
                    COUNT(t.id) as tickets_sold
                FROM screenings s
                JOIN movies m ON s.movie_id = m.id
                LEFT JOIN tickets t ON s.id = t.screening_id
                GROUP BY s.id, m.title
                ORDER BY tickets_sold DESC";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<(int, string, int)>();
        while (reader.Read())
        {
            result.Add((
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetInt32(2)
            ));
        }
        return result;
    }

    public List<(string MovieTitle, decimal AvgPrice)> GetAverageTicketPriceByMovie()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"
                SELECT 
                    m.title,
                    COALESCE(AVG(t.price), 0) as avg_price
                FROM movies m
                LEFT JOIN screenings s ON m.id = s.movie_id
                LEFT JOIN tickets t ON s.id = t.screening_id
                GROUP BY m.id, m.title
                HAVING AVG(t.price) IS NOT NULL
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

    public List<(int TicketId, string MovieTitle, string TheaterName, string SeatNumber, string CustomerName, decimal Price)> GetAllTicketsWithDetails()
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"
                SELECT 
                    t.id,
                    m.title,
                    th.name,
                    t.seat_number,
                    t.customer_name,
                    t.price
                FROM tickets t
                JOIN screenings s ON t.screening_id = s.id
                JOIN movies m ON s.movie_id = m.id
                JOIN theaters th ON s.theater_id = th.id
                ORDER BY t.id";

        using var command = new NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();

        var result = new List<(int, string, string, string, string, decimal)>();
        while (reader.Read())
        {
            result.Add((
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetString(4),
                reader.GetDecimal(5)
            ));
        }
        return result;
    }
    public void UpdateTicket(Ticket ticket)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"UPDATE tickets SET screening_id = @screening_id, customer_name = @customer_name, seat_number = @seat_number, price = @price WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@screening_id", ticket.ScreeningId);
        command.Parameters.AddWithValue("@customer_name", ticket.CustomerName);
        command.Parameters.AddWithValue("@seat_number", ticket.SeatNumber);
        command.Parameters.AddWithValue("@price", ticket.Price);
        command.Parameters.AddWithValue("@id", ticket.Id);
        command.ExecuteNonQuery();
    }
}
