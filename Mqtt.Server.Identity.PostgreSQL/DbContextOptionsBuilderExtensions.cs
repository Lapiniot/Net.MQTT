using static Npgsql.NameTranslation.NpgsqlSnakeCaseNameTranslator;

namespace Mqtt.Server.Identity.PostgreSQL;

public static class DbContextOptionsBuilderExtensions
{
    extension(DbContextOptionsBuilder builder)
    {
        public DbContextOptionsBuilder ConfigureNpgsql(string connectionString)
        {
            return builder
#if NET10_0
                .UseModel(Compiled.ApplicationDbContextModel.Instance)
#else
#warning TODO: Optimized compiled model is not available for this target framework
#endif
                .UseNpgsql(connectionString, options => options
                    .MigrationsHistoryTable(ConvertToSnakeCase("__EFMigrationsHistory"))
                    .MigrationsAssembly(typeof(ApplicationDbContextFactory).Assembly))
                .WithConvention<SnakeCaseNamingConvention>();
        }
    }
}