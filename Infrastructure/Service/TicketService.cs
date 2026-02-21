using System;
using Domain;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class TicketService : ITicketService
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    public void AddTicket(Ticket ticket)
    {
       using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"INSERT INTO tickets (screening_id, customer_name, seat_number, price) VALUES ({ticket.ScreeningId}, '{ticket.CustomerName}', '{ticket.SeatNumber}', {ticket.Price})";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public bool BuyTicket(int screeningId, string customerName, string seatNumber)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT available_seats FROM screenings WHERE id = {screeningId}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            int availableSeats = reader.GetInt32(0);
            if (availableSeats > 0)
            {
                reader.Close();
                var updateSql = $"UPDATE screenings SET available_seats = available_seats - 1 WHERE id = {screeningId}";
                using var updateCommand = new Npgsql.NpgsqlCommand(updateSql, connection);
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
        var sql = $"DELETE FROM tickets WHERE id = {id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public List<Ticket> GetAllTickets()
    {
      using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.movie_title, s.theater_name, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id";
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
                MovieTitle = reader.GetString(5),
                TheaterName = reader.GetString(6),
                ScreeningTime = reader.GetDateTime(7)
            });
        }
        return tickets;
    }

    public Dictionary<string, int> GetSoldTicketsCountPerMovie()
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT s.movie_title, COUNT(*) FROM tickets t JOIN screenings s ON t.screening_id = s.id GROUP BY s.movie_title";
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
        var sql = $"SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.movie_title, s.theater_name, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id WHERE t.id = {id}"; 
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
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
                MovieTitle = reader.GetString(5),
                TheaterName = reader.GetString(6),
                ScreeningTime = reader.GetDateTime(7)
            };
        }
        return null!;
    }

    public List<Ticket> GetTicketsByMovie(int movieId)
    {
       using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.movie_title, s.theater_name, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id WHERE s.movie_id = {movieId}";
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
                MovieTitle = reader.GetString(5),
                TheaterName = reader.GetString(6),
                ScreeningTime = reader.GetDateTime(7)
            });
        }
        return tickets;
    }

    public List<Ticket> GetTicketsByTheater(int theaterId)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT t.id, t.screening_id, t.customer_name, t.seat_number, t.price, s.movie_title, s.theater_name, s.screening_time FROM tickets t JOIN screenings s ON t.screening_id = s.id WHERE s.theater_id = {theaterId}";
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
                MovieTitle = reader.GetString(5),
                TheaterName = reader.GetString(6),
                ScreeningTime = reader.GetDateTime(7)
            });
        }
        return tickets;
    }
    

    public void UpdateTicket(Ticket ticket)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"UPDATE tickets SET screening_id = {ticket.ScreeningId}, customer_name = '{ticket.CustomerName}', seat_number = '{ticket.SeatNumber}', price = {ticket.Price} WHERE id = {ticket.Id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}
