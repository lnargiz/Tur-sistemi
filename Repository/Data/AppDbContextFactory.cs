using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System.Text.Json;

namespace Repository.Data;

public class AppDbContextFactory : IDesignTimeDbContextFactory<AppDbContext>
{
    public AppDbContext CreateDbContext(string[] args)
    {
        string path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        using JsonDocument json = JsonDocument.Parse(File.ReadAllText(path));

        string? connection = json.RootElement
            .GetProperty("ConnectionStrings")
            .GetProperty("Default")
            .GetString();

        var options = new DbContextOptionsBuilder<AppDbContext>();

        options.UseSqlServer(connection, sql => sql.CommandTimeout(15));

        return new AppDbContext(options.Options);
    }
}