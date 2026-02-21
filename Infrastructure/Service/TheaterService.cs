using System;
using Domain;
using Infrastructure.Interface;

namespace Infrastructure.Service;

public class TheaterService : ITheater
{
    private const string connectionString = "Host=localhost;Database=theater;Username=postgres;Password=mai2026;Port=5432";
    public void AddTheater(Theater theater)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"INSERT INTO theaters (name, location,manager,phone,capacity) VALUES ('{theater.Name}', '{theater.Location}', '{theater.Manager}', '{theater.Phone}', '{theater.Capacity}')";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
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
                Manager=reader.GetString(3),
                Phone=reader.GetString(4),
                Capacity=reader.GetInt32(5)
            };
            theaters.Add(theater);
        }
        return theaters;
    }

    public Theater GetTheaterById(int id)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"SELECT * FROM theaters WHERE id = {id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        using var reader = command.ExecuteReader();
        {
            return new Theater
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Location = reader.GetString(2),
                Manager=reader.GetString(3),
                Phone=reader.GetString(4),
                Capacity=reader.GetInt32(5)
            };
        }
    }

    public void UpdateTheater(Theater theater)
    {
        using var connection = new Npgsql.NpgsqlConnection(connectionString);
        connection.Open();
        var sql = $"UPDATE theaters SET name='{theater.Name}', location='{theater.Location}', manager='{theater.Manager}', phone='{theater.Phone}', capacity='{theater.Capacity}' WHERE id={theater.Id}";
        using var command = new Npgsql.NpgsqlCommand(sql, connection);
        command.ExecuteNonQuery();
    }
}
