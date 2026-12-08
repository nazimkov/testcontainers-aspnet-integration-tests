using System.Net.Http.Json;
using System.Net.Http;
using System.Threading.Tasks;

namespace IntegrationContainers.API.Tests.Extensions
{
    public static class HttpResponseMessageExtensions
    {
        public static async Task<T> DeserializeResponseAsync<T>(this Task<HttpResponseMessage> message)
            where T : class
        {
            var messageValue = await message;
            return await messageValue.DeserializeResponseAsync<T>();
        }

        public static async Task<T> DeserializeResponseAsync<T>(this HttpResponseMessage message)
            where T : class
        {
            message.EnsureSuccessStatusCode();
            return await message.Content.ReadFromJsonAsync<T>();
        }
    }
}