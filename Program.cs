using Microsoft.Data.SqlClient;
using System.Data;
using WebApplication10.Data;
using WebApplication10.Services;
using WebApplication10.Services.Implementations;
using Microsoft.AspNetCore.Session;

namespace WebApplication10
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            builder.Services.AddControllersWithViews();
            builder.Services.AddSingleton<IDbConnection>(new SqlConnection(builder.Configuration.GetConnectionString("Default")));
            builder.Services.AddScoped<DatabaseContext>();
            builder.Services.AddScoped<IEmployeeService, EmployeeService>();
            builder.Services.AddScoped<IUserRepositoryService, UserRepositoryServiceImpl>();


            builder.Services.AddDistributedMemoryCache();


            var app = builder.Build();



            //app.UseSession();
            app.UseCookiePolicy();
            app.UseRouting();
            app.UseAuthorization();
            


            

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Account}/{action=Login}/{id?}"
            );


            app.UseStaticFiles();


            app.Run();
        }
    }
}
