using TantaBlazorAppConsumer.Models;

namespace TantaBlazorAppConsumer.Services
{
    public interface IDepartmentService
    {
        Task<List<Department>> GetAllAsync();
    }
}
