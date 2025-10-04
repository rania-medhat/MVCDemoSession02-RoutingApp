namespace DemoSession02MVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            #region register services in DI Container
            builder.Services.AddControllersWithViews();
            #endregion

            var app = builder.Build();
            #region MapGet
            ////default
            //app.MapGet("/", () => "Hello World!");
            ////static segment
            //app.MapGet("/rania", () => "Hello rania!");
            ////dynamic segment
            //app.MapGet("/{name}", async(context) =>
            //{
            //    var name = context.GetRouteValue("name");
            //    context.Response.WriteAsync($"Hello {name}!");
            //}
            //);
            #endregion

            app.UseStaticFiles();
            app.MapControllerRoute(
                name: "default",
                pattern: "{Controller=Home}/{Action=Index}/{id:int?}"
                );

            app.Run();
        }
    }
}
