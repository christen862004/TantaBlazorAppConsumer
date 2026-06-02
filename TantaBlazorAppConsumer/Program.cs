using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using TantaBlazorAppConsumer.Services;

namespace TantaBlazorAppConsumer
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebAssemblyHostBuilder.CreateDefault(args);
            builder.RootComponents.Add<App>("#app");
            builder.RootComponents.Add<HeadOutlet>("head::after");

            builder.Services.AddHttpClient<IEmployeeService, EmployeeServices>(httpclient =>
            {
                httpclient.BaseAddress = new Uri(builder.Configuration["ApiURL"]);

            });//domain
            builder.Services.AddHttpClient<IDepartmentService, DepartmentService>(httpclient =>
            {
                httpclient.BaseAddress = new Uri(builder.Configuration["ApiURL"]);
            });//differst restful api domain

            //builder.Services.AddScoped(
            //    sp =>
            //    new HttpClient { BaseAddress = new Uri(builder.Configuration["ApiURL"]) });//appsetting

            await builder.Build().RunAsync();
        }
    }
}
