using System.Globalization;
using Microsoft.Data.Sqlite;
using PersonalDataBank.Models;

namespace PersonalDataBank.Data;

public sealed class ClientRepository(Database database) : IClientRepository
{
    public IReadOnlyList<ClientStatus> GetStatuses()
    {
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name FROM ClientStatuses ORDER BY Id";
        using var reader = command.ExecuteReader();
        var result = new List<ClientStatus>();
        while (reader.Read()) result.Add(new(reader.GetInt32(0), reader.GetString(1)));
        return result;
    }

    public IReadOnlyList<Client> GetAll()
    {
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            SELECT c.Id, c.LastName, c.FirstName, c.MiddleName, c.BirthDate,
                   c.Phone, c.Email, c.Address, c.StatusId, s.Name
            FROM Clients c INNER JOIN ClientStatuses s ON s.Id = c.StatusId
            ORDER BY c.LastName, c.FirstName, c.Id
            """;
        using var reader = command.ExecuteReader();
        var clients = new List<Client>();
        while (reader.Read())
        {
            clients.Add(new Client
            {
                Id = reader.GetInt64(0), LastName = reader.GetString(1),
                FirstName = reader.GetString(2), MiddleName = reader.GetString(3),
                BirthDate = DateTime.ParseExact(reader.GetString(4), "yyyy-MM-dd", CultureInfo.InvariantCulture),
                Phone = reader.GetString(5), Email = reader.GetString(6), Address = reader.GetString(7),
                StatusId = reader.GetInt32(8), StatusName = reader.GetString(9)
            });
        }
        return clients;
    }

    public long Insert(Client client)
    {
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            INSERT INTO Clients (LastName, FirstName, MiddleName, BirthDate, Phone, Email, Address, StatusId)
            VALUES ($last, $first, $middle, $birth, $phone, $email, $address, $status);
            SELECT last_insert_rowid();
            """;
        AddParameters(command, client);
        return (long)command.ExecuteScalar()!;
    }

    public void Update(Client client)
    {
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = """
            UPDATE Clients SET LastName=$last, FirstName=$first, MiddleName=$middle,
                BirthDate=$birth, Phone=$phone, Email=$email, Address=$address, StatusId=$status
            WHERE Id=$id
            """;
        AddParameters(command, client);
        command.Parameters.AddWithValue("$id", client.Id);
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Клиент уже удален. Обновите список.");
    }

    public void Delete(long id)
    {
        using var connection = database.OpenConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Clients WHERE Id=$id";
        command.Parameters.AddWithValue("$id", id);
        if (command.ExecuteNonQuery() != 1) throw new InvalidOperationException("Клиент уже удален. Обновите список.");
    }

    private static void AddParameters(SqliteCommand command, Client client)
    {
        command.Parameters.AddWithValue("$last", client.LastName);
        command.Parameters.AddWithValue("$first", client.FirstName);
        command.Parameters.AddWithValue("$middle", client.MiddleName);
        command.Parameters.AddWithValue("$birth", client.BirthDate.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        command.Parameters.AddWithValue("$phone", client.Phone);
        command.Parameters.AddWithValue("$email", client.Email);
        command.Parameters.AddWithValue("$address", client.Address);
        command.Parameters.AddWithValue("$status", client.StatusId);
    }
}
