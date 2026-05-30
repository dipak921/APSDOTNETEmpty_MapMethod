namespace APSDOTNETEmpty_MapMethod
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);


            var app = builder.Build();
            app.UseRouting();

            // 1st
            //app.MapGet("/", () => "Hello World!"); 

            //2nd
            //app.MapGet("/", () => "Hello World == get!");
            //app.MapPut("/", () => "Hello World == Put");
            //app.MapPost("/", () => "Hello World == Post");
            //app.MapDelete("/", () => "Hello World == Delete");

            //3rd
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapGet("/Home", async (context) =>
                {
                    await context.Response.WriteAsync("This is Home Page - Get");
                }
                );
            });

            //--------------
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapPut("/Home", async (context) =>
                {
                    await context.Response.WriteAsync("This is Home Page - Put");
                }
                );
            });

            //--------------
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapPost("/Home", async (context) =>
                {
                    await context.Response.WriteAsync("This is Home Page - Post");
                }
                );
            });

            //--------------
            app.UseEndpoints(endpoints =>
            {
                endpoints.MapDelete("/Home", async (context) =>
                {
                    await context.Response.WriteAsync("This is Home Page - Delete");
                }
                );
            });






            //----------------
            //4th

            app.MapGet("/Home", async (context) =>
            {
                await context.Response.WriteAsync("This is Home Page - Get");
            }
            );






            app.Run();
        }
    }
}
