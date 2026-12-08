using IntegrationContainers.API.Tests.Fixtures;
using IntegrationContainers.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Respawn;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;

namespace IntegrationContainers.API.Tests
{
    public abstract class ControllerTestsBase : IAsyncLifetime
    {
        protected HttpClient Client { get; }
        protected UsersDataContext Context { get; }

        private readonly IServiceScope _scope;
        private readonly string _connectionString;

        public ControllerTestsBase(IntegrationContainersAppFactory integrationContainersFixture)
        {
            Client = integrationContainersFixture.Client;
            _scope = integrationContainersFixture.Services.CreateScope();
            _connectionString = integrationContainersFixture.ConnectionString;
            Context = _scope.ServiceProvider.GetRequiredService<UsersDataContext>();
        }

        public async Task InitializeAsync()
        {
            await using var connection = new SqlConnection(_connectionString);
            await connection.OpenAsync();
            var respawner = await Respawner.CreateAsync(connection, new RespawnerOptions
            {
                TablesToIgnore = new Respawn.Graph.Table[] { "__EFMigrationsHistory" }
            });
            await respawner.ResetAsync(connection);
        }

        public Task DisposeAsync()
        {
            _scope.Dispose();
            return Task.CompletedTask;
        }
    }
}
