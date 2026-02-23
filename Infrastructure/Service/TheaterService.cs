using System;
using Domain;
using Infrastructure.Interface;
using Npgsql;

namespace Infrastructure.Service;

public class TheaterService : ITheater
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    public void AddTheater(Theater theater)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"INSERT INTO theaters (name, location,manager,phone,capacity) VALUES (@name, @location, @manager, @phone, @capacity)";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@name", theater.Name);
        command.Parameters.AddWithValue("@location", theater.Location);
        command.Parameters.AddWithValue("@manager", theater.Manager);
        command.Parameters.AddWithValue("@phone", theater.Phone);
        command.Parameters.AddWithValue("@capacity", theater.Capacity);
        command.ExecuteNonQuery();
    }

    public List<string> GetTheatersByMovieTitle(string movieTitle)
    {
        using var connection = new NpgsqlConnection(connectionString);
        connection.Open();

        var sql = @"
                SELECT DISTINCT t.name
                FROM theaters t
                JOIN screenings s ON t.id = s.theater_id
                JOIN movies m ON s.movie_id = m.id
                WHERE m.title ILIKE @movieTitle
                ORDER BY t.name";

        using var command = new NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue("@movieTitle", $"%{movieTitle}%");

        using var reader = command.ExecuteReader();

        var theaters = new List<string>();
        while (reader.Read())
        {
            theaters.Add(reader.GetString(0));
        }
        return theaters;
    }

    public void DeleteTheater(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"DELETE FROM theaters WHERE id = {id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }

    public List<Theater> GetAllTheaters()
    {
        var theaters = new List<Theater>();
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = "SELECT * FROM theaters";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            var theater = new Theater
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Location = reader.GetString(2),
                Manager = reader.GetString(3),
                Phone = reader.GetString(4),
                Capacity = reader.GetInt32(5)
            };
            theaters.Add(theater);
        }
        return theaters;
    }

    public Theater GetTheaterById(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT * FROM theaters WHERE id = @id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue(@"id", id);
        using var reader = command.ExecuteReader();
        {
            return new Theater
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Location = reader.GetString(2),
                Manager = reader.GetString(3),
                Phone = reader.GetString(4),
                Capacity = reader.GetInt32(5)
            };
        }
    }

    public void UpdateTheater(Theater theater)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"UPDATE theaters SET name=@name, location=@location, manager=@manger, phone=@phone, capacity=@capacity WHERE id=@id";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.Parameters.AddWithValue(@"name", theater.Name);
        command.Parameters.AddWithValue("@location", theater.Location);
        command.Parameters.AddWithValue("@manager", theater.Manager);
        command.Parameters.AddWithValue("@phone", theater.Phone);
        command.Parameters.AddWithValue("@capacity", theater.Capacity);
        command.Parameters.AddWithValue("@id", theater.Id);
        command.ExecuteNonQuery();
    }
}
