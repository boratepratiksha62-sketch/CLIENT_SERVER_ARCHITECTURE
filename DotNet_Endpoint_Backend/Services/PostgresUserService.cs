using System.Text.Json;
using DemoApp.Models;
using Npgsql;
using NpgsqlTypes;

namespace DemoApp.Services;

public class PostgresUserService : IUserService
{
    private static readonly JsonElement EmptyJson = JsonDocument.Parse("{}").RootElement.Clone();
    private readonly NpgsqlDataSource dataSource;

    public PostgresUserService(string databaseUrl)
    {
        dataSource = NpgsqlDataSource.Create(BuildConnectionString(databaseUrl));
    }

    public async Task InitDbAsync()
    {
        await using var cmd = dataSource.CreateCommand("""
            CREATE TABLE IF NOT EXISTS users(
                id SERIAL PRIMARY KEY,
                name TEXT,
                age INTEGER,
                place TEXT,
                technologies TEXT[] DEFAULT '{}',
                info JSONB DEFAULT '{}'::jsonb
            );
            """);

        await cmd.ExecuteNonQueryAsync();
        Console.WriteLine("Connected to Neon PostgreSQL");
    }

    public async Task<List<User>> GetAllAsync()
    {
        await using var cmd = dataSource.CreateCommand(
            "SELECT id, name, age, place, technologies, info FROM users ORDER BY id ASC");
        await using var reader = await cmd.ExecuteReaderAsync();

        var users = new List<User>(); // 
        while(await reader.ReadAsync())
        {
            users.Add(ReadUser(reader));
        }
        return users;
    }

    public async Task<User> CreateAsync(UserInput input)
    {
        await using var cmd = dataSource.CreateCommand("""
            INSERT INTO users (name, age, place, technologies, info)
            VALUES ($1, $2, $3, $4, $5)
            RETURNING id, name, age, place, technologies, info
            """);

        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Name ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Text });
        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Age ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Integer });
        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Place ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Text });
        cmd.Parameters.Add(new NpgsqlParameter { Value = input.Technologies ?? [], NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Text });
        cmd.Parameters.Add(new NpgsqlParameter { Value = input.Info?.GetRawText() ?? "{}", NpgsqlDbType = NpgsqlDbType.Jsonb });

        await using var reader = await cmd.ExecuteReaderAsync();
        await reader.ReadAsync();
        return ReadUser(reader);
    }

    public async Task<User> UpdateAsync(int userid, UserInput input)
    {
        await using var cmd = dataSource.CreateCommand("""
            UPDATE users
            SET name = COALESCE($1, name),
                age = COALESCE($2, age),
                place = COALESCE($3, place),
                technologies = COALESCE($4, technologies),
                info = COALESCE($5, info)
            WHERE id = $6
            RETURNING id, name, age, place, technologies, info
            """);

        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Name ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Text });
        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Age ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Integer });
        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Place ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Text });
        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Technologies ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Array | NpgsqlDbType.Text });
        cmd.Parameters.Add(new NpgsqlParameter { Value = (object)input.Info?.GetRawText() ?? DBNull.Value, NpgsqlDbType = NpgsqlDbType.Jsonb });
        cmd.Parameters.Add(new NpgsqlParameter { Value = userid, NpgsqlDbType = NpgsqlDbType.Integer });

        await using var reader = await cmd.ExecuteReaderAsync();
        if(!await reader.ReadAsync())
            return null;

        return ReadUser(reader);
    }

    public async Task<User> DeleteAsync(int userid)
    {
        await using var cmd = dataSource.CreateCommand("""
            DELETE FROM users
            WHERE id = $1
            RETURNING id, name, age, place, technologies, info
            """);
        cmd.Parameters.Add(new NpgsqlParameter { Value = userid, NpgsqlDbType = NpgsqlDbType.Integer });

        await using var reader = await cmd.ExecuteReaderAsync();
        if(!await reader.ReadAsync())
            return null;

        return ReadUser(reader);
    }

    private static User ReadUser(NpgsqlDataReader reader)
    {
        return new User
        {
            Id = reader.GetInt32(0),
            Name = reader.IsDBNull(1) ? null : reader.GetString(1),
            Age = reader.IsDBNull(2) ? null : reader.GetInt32(2),
            Place = reader.IsDBNull(3) ? null : reader.GetString(3),
            Technologies = reader.IsDBNull(4) ? [] : reader.GetFieldValue<string[]>(4),
            Info = reader.IsDBNull(5) ? EmptyJson : JsonDocument.Parse(reader.GetString(5)).RootElement.Clone()
        };
    }

    private static string BuildConnectionString(string databaseUrl)
    {
        if(!databaseUrl.StartsWith("postgres://", StringComparison.OrdinalIgnoreCase) &&
           !databaseUrl.StartsWith("postgresql://", StringComparison.OrdinalIgnoreCase))
        {
            return databaseUrl;
        }

        var uri = new Uri(databaseUrl);
        var userInfo = uri.UserInfo.Split(':', 2);

        var builder = new NpgsqlConnectionStringBuilder
        {
            Host = uri.Host,
            Port = uri.Port > 0 ? uri.Port : 5432,
            Database = uri.AbsolutePath.TrimStart('/'),
            Username = Uri.UnescapeDataString(userInfo[0]),
            Password = userInfo.Length > 1 ? Uri.UnescapeDataString(userInfo[1]) : "",
            SslMode = SslMode.Require
        };

        return builder.ConnectionString;
    }
}
