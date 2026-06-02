using TantaBlazorAppConsumer.Models;

namespace TantaBlazorAppConsumer.Services
{
    public interface IEmployeeService
    {
        Task<List<Employee>> GetAllAsyn();
        Task<Employee> GetByIdAsyn(int id);
        Task AddAsyn(Employee employee);
        Task Update(int id,Employee employee);
        Task Delete(int id);
    }
}
