using Microsoft.AspNetCore.Components;
using TantaBlazorAppConsumer.Models;
using TantaBlazorAppConsumer.Services;

namespace TantaBlazorAppConsumer.Pages.EmployeePages
{
    public partial class AllEmpComponent
    {
        [Inject]
        public IEmployeeService EmpService { get; set; }

        public List<Employee>   EmpList { get; set; }

        protected override async Task OnInitializedAsync()
        {
             EmpList=await EmpService.GetAllAsyn();
             base.OnInitializedAsync();
        }
    }
}
