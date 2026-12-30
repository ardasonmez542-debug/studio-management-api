using Npgsql;

namespace StudioManagement.Repositories;

// PostgreSQL'e SQL gönderen küçük yardımcı.
// Değerler SQL metnine eklenmez, ayrı parametre olarak gönderilir (SQL injection'a karşı).
public class Database(NpgsqlDataSource dataSource)
{
    public NpgsqlConnection Open() => dataSource.OpenConnection();

    // Sorguyu çalıştırır ve her satırı "read" fonksiyonuyla bir C# kaydına çevirir.
    public List<T> Query<T>(string sql, Func<NpgsqlDataReader, T> read, params (string Name, object Value)[] parameters)
    {
        using var connection = Open();
        using var command = CreateCommand(connection, sql, parameters);
        using var reader = command.ExecuteReader();

        var rows = new List<T>();
        while (reader.Read()) rows.Add(read(reader));
        return rows;
    }

    // Tek satır döndürmesi gereken ekleme ve güncellemeler için.
    public T QueryOne<T>(string sql, Func<NpgsqlDataReader, T> read, params (string Name, object Value)[] parameters)
    {
        var rows = Query(sql, read, parameters);
        if (rows.Count != 1) throw new KeyNotFoundException("Kayıt bulunamadı.");
        return rows[0];
    }

    // Satır döndürmeyen komutlar için; değişen satır sayısını verir.
    public int Execute(string sql, params (string Name, object Value)[] parameters)
    {
        using var connection = Open();
        using var command = CreateCommand(connection, sql, parameters);
        return command.ExecuteNonQuery();
    }

    public static NpgsqlCommand CreateCommand(NpgsqlConnection connection, string sql, params (string Name, object Value)[] parameters)
    {
        var command = new NpgsqlCommand(sql, connection);
        foreach (var (name, value) in parameters)
        {
            // Yeni kayıtta @id kullanılmaz; sorguda geçmeyen değer gönderilmez.
            if (sql.Contains("@" + name)) command.Parameters.AddWithValue(name, value);
        }
        return command;
    }
}
