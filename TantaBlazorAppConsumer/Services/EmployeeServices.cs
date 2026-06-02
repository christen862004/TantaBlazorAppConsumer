using System.Net.Http.Json;
using TantaBlazorAppConsumer.Models;

namespace TantaBlazorAppConsumer.Services
{
    public class EmployeeServices : IEmployeeService
    {
        HttpClient _httpClient;
        public EmployeeServices(HttpClient httpClient)
        {
            _httpClient =httpClient;
            //_httpClient.BaseAddress =new Uri("http://localhost:24406/");
        }

        public  Task<List<Employee>> GetAllAsyn()
        {
           
             return  _httpClient.GetFromJsonAsync<List<Employee>>("api/Emps");//http://localhost:24406//api/Emps"
        }


        public Task AddAsyn(Employee employee)
        {
           return _httpClient.PostAsJsonAsync<Employee>("api/Emps", employee);
        }

        public Task Delete(int id)
        {
            return _httpClient.DeleteAsync($"api/Emps/{id}");
        }


        public Task<Employee> GetByIdAsyn(int id)
        {
            return _httpClient.GetFromJsonAsync<Employee>($"api/Emps/{id}");//http://localhost:24406//api/Emps"

        }

        public Task Update(int id,Employee employee)
        {
           return _httpClient.PutAsJsonAsync<Employee>($"api/Emps/{id}", employee);
        }
    }
}
