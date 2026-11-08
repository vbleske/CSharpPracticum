using System.IO;
using System.Reflection;
using Microsoft.Data.Sqlite;

namespace PersonalDataBank.Data;

public sealed class Database
{
    public string FilePath { get; }
    public Database(string filePath) => FilePath = Path.GetFullPath(filePath);

    public SqliteConnection OpenConnection()
    {
        var connection = new SqliteConnection(new SqliteConnectionStringBuilder
        {
            DataSource = FilePath,
            ForeignKeys = true,
            DefaultTimeout = 3,
            Pooling = false
        }.ToString());
        try { connection.Open(); return connection; }
        catch { connection.Dispose(); throw; }
    }

    public void Initialize()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(FilePath)!);
        using var stream = Assembly.GetExecutingAssembly()
            .GetManifestResourceStream("PersonalDataBank.Data.schema.sql")
            ?? throw new InvalidOperationException("Не найден SQL-скрипт базы данных.");
        using var reader = new StreamReader(stream);
        using var connection = OpenConnection();
        using var transaction = connection.BeginTransaction();
        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = reader.ReadToEnd();
        command.ExecuteNonQuery();
        transaction.Commit();
    }
}
