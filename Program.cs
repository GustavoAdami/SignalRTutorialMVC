/**
 * This project is based on the official Microsoft tutorial for SignalR, which can be found at:
 * https://learn.microsoft.com/en-us/aspnet/core/tutorials/signalr
 */
using SignalRTutorial.Hubs;

namespace SignalRTutorialMVC
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            builder.Services.AddControllersWithViews();

            // Step 1: Register SignalR services in the dependency injection container.
            // This enables real-time, bidirectional communication between server and clients.
            builder.Services.AddSignalR();

            var app = builder.Build();

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
            }
            app.UseStaticFiles();

            // Step 2: Create and Map the ChatHub class to a URL endpoint (/chatHub).
            // Clients will connect to this URL to establish a SignalR connection.
            app.MapHub<ChatHub>("/chatHub");

            // Step 3 - Install and use the JavaScript client via npm or CDN or LibMan - Right click the Project -> Add -> Client-Side Library -> Library @microsoft/signalr@latest
            // This allows the client-side JavaScript code to use the SignalR library to connect to the ChatHub and send/receive messages.
            // See wwwroot/lib/signalr/signalr.js for the SignalR client library that was installed via LibMan.
            // See wwwroot/js/chat.js for the client-side code that interacts with the ChatHub.
            // Add the following scripts to the View/Page that will use the functionality:
            // <script src="~/lib/signalr/signalr.js"></script>
            // <script src="~/js/chat.js"></script>

            app.UseRouting();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}
