using System.Net.Http.Json;
using TantaBlazorAppConsumer.Models;

namespace TantaBlazorAppConsumer.Services
{
    public class DepartmentService : IDepartmentService
    {
        HttpClient client;
        public DepartmentService(HttpClient _client)//inject or create
        {
            client = _client;
            //client = new HttpClient();
            //client.BaseAddress = new Uri("http://localhost:24406/");
        }
        public Task<List<Department>> GetAllAsync()
        {
            return client.GetFromJsonAsync<List<Department>>("api/Department");
        }
    }
}
