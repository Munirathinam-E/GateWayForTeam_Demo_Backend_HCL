using Ocelot.DependencyInjection;
using Ocelot.Middleware;

namespace GateWayForTeam
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Load Ocelot configuration
            builder.Configuration.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

            // Add Ocelot services BEFORE building the app
            builder.Services.AddOcelot();

            var app = builder.Build();

            // Optional test endpoint
            app.MapGet("/", () => "Hello World!");

            // Use Ocelot middleware
            await app.UseOcelot();

            app.Run();
        }
    }
}
