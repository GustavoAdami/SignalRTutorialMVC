using Microsoft.AspNetCore.SignalR;

namespace SignalRTutorial.Hubs
{
    // A Hub is the central server-side class in SignalR.
    // It handles incoming connections and acts as a communication bridge
    // between the server and all connected clients.
    public class ChatHub : Hub
    {
        // This method is called by a client to send a message.
        // SignalR automatically routes client invocations to this method by name.
        public async Task SendMessage(string user, string message)
        {
            // Broadcast the message to ALL connected clients by invoking
            // their "ReceiveMessage" handler with the user and message arguments.
            await Clients.All.SendAsync("ReceiveMessage", user, message);
        }
    }
}
