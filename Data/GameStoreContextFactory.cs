using GameStore.Api.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace GameStore.Api;

public class GameStoreContextFactory : IDesignTimeDbContextFactory<GameStoreContext>
{
    public GameStoreContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<GameStoreContext>();

        // Строка подключения должна совпадать с той, что в appsettings.json
        optionsBuilder.UseSqlite("Data Source=GameStore.db");

        return new GameStoreContext(optionsBuilder.Options);
    }
}
