using System.Net.Sockets;
using Npgsql;
using StudioManagement.Repositories;
using StudioManagement.Services;

namespace StudioManagement.Setup;

// Verinin nerede tutulacağını seçer. Seçim, Storage:Provider ayarından okunur.
public static class StorageSetup
{
    public static void AddStorage(this WebApplicationBuilder builder)
    {
        builder.Services.AddSingleton<GymClock>();

        var provider = builder.Configuration["Storage:Provider"] ?? "Memory";
        if (provider == "Memory")
            builder.Services.AddSingleton<IGymRepository>(CreateMemoryRepository);
        else if (provider == "Postgres")
            AddSupabase(builder);
        else
            throw new InvalidOperationException("Storage:Provider yalnızca Memory veya Postgres olabilir.");
    }

    // Supabase'e ulaşılamıyorsa API açılırken durur; sessizce örnek veriye geçilmez.
    public static void CheckStorage(this WebApplication app)
    {
        try
        {
            var repository = app.Services.GetRequiredService<IGymRepository>();
            if (repository is PostgresGymRepository supabase) supabase.CheckConnection();

            var source = repository is PostgresGymRepository ? "Supabase" : "Bellek (örnek veri)";
            app.Logger.LogInformation("Veri kaynağı: {Source}", source);
        }
        catch (Exception error) when (error is NpgsqlException or TimeoutException or SocketException)
        {
            throw new InvalidOperationException($"Supabase'e bağlanılamadı: {error.Message} README'deki Supabase adımlarını kontrol edin.");
        }
    }

    // "dotnet run -- --ornek-veri" komutu: boş veritabanına örnek kayıtları ekler.
    public static void AddSampleData(this WebApplication app)
    {
        var repository = app.Services.GetRequiredService<IGymRepository>();
        if (repository.GetMembers().Count > 0 || repository.GetPlans().Count > 0)
        {
            Console.WriteLine("Veritabanında kayıt var; örnek veri eklenmedi.");
            return;
        }
        SampleData.Fill(repository, app.Services.GetRequiredService<GymClock>());
        Console.WriteLine("Örnek veri eklendi.");
    }

    private static IGymRepository CreateMemoryRepository(IServiceProvider services)
    {
        var repository = new MemoryGymRepository();
        SampleData.Fill(repository, services.GetRequiredService<GymClock>());
        return repository;
    }

    private static void AddSupabase(WebApplicationBuilder builder)
    {
        // Bağlantı bilgisi ve şifre kodda değil, .NET user-secrets alanındadır.
        var connection = builder.Configuration.GetConnectionString("GymDatabase");
        if (string.IsNullOrWhiteSpace(connection))
            throw new InvalidOperationException("Supabase bağlantısı ayarlanmamış. python3 scripts/supabase_ayarla.py komutunu çalıştırın.");

        try
        {
            var settings = new NpgsqlConnectionStringBuilder(connection) { IncludeErrorDetail = false };
            builder.Services.AddSingleton(_ => NpgsqlDataSource.Create(settings.ConnectionString));
        }
        catch (ArgumentException)
        {
            throw new InvalidOperationException("Supabase bağlantı bilgisi geçersiz. python3 scripts/supabase_ayarla.py komutunu yeniden çalıştırın.");
        }
        builder.Services.AddSingleton<Database>();
        builder.Services.AddSingleton<IGymRepository, PostgresGymRepository>();
    }
}
