using Microsoft.AspNetCore.Components;
using TantaBlazorAppConsumer.Models;
using TantaBlazorAppConsumer.Services;

namespace TantaBlazorAppConsumer.Pages.EmployeePages
{
    public partial class EditEmpComponent
    {
        [Parameter]
        public int Id { get; set; }

        [Inject]
        public IEmployeeService EmpSerivce { get; set; }
        [Inject]
        public IDepartmentService DeptService { get; set; }
        [Inject]
        public NavigationManager NavManager { get; set; }
        public Employee EmpObject { get; set; }
        public List<Department> DeptList { get; set; }

        protected override async Task OnInitializedAsync()
        {
             EmpObject = await EmpSerivce.GetByIdAsyn(Id);
             DeptList = await DeptService.GetAllAsync();
             base.OnInitializedAsync();
        }
        public async void Save()
        {
           await EmpSerivce.Update(Id, EmpObject);
            NavManager.NavigateTo("/Emps");
        }
    }
}
