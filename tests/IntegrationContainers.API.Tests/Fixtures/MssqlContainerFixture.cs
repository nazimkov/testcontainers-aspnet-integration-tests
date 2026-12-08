using System.Threading.Tasks;
using Testcontainers.MsSql;
using Xunit;

namespace IntegrationContainers.API.Tests.Fixtures
{
    public class MssqlContainerFixture : IAsyncLifetime
    {
        public MsSqlContainer Container { get; }

        public string Password { get; } = "Pass@word!";

        public MssqlContainerFixture()
        {
            Container = new MsSqlBuilder("mcr.microsoft.com/mssql/server:2025-latest")
                .WithPassword(Password)
                .Build();
        }

        public Task InitializeAsync() => Container.StartAsync();

        public Task DisposeAsync() => Container.DisposeAsync().AsTask();
    }
}
