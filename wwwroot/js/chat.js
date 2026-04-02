"use strict";

// Build a connection to the SignalR hub at the /chatHub endpoint.
// HubConnectionBuilder configures how the client connects to the server.
var connection = new signalR.HubConnectionBuilder().withUrl("/chatHub").build();

// Disable the send button until the connection is fully established.
document.getElementById("sendButton").disabled = true;

// Register a client-side handler named "ReceiveMessage".
// The server calls this handler (via Clients.All.SendAsync) to push messages to all clients.
connection.on("ReceiveMessage", function (user, message) {
    var li = document.createElement("li");
    document.getElementById("messagesList").appendChild(li);
    // We can assign user-supplied strings to an element's textContent because it
    // is not interpreted as markup. If you're assigning in any other way, you
    // should be aware of possible script injection concerns.
    li.textContent = `${user} says ${message}`;
});

// Start the connection. Once established, enable the send button.
// If the connection fails, log the error to the console.
connection.start().then(function () {
    document.getElementById("sendButton").disabled = false;
}).catch(function (err) {
    return console.error(err.toString());
});

// When the user clicks Send, invoke the "SendMessage" method on the hub.
// connection.invoke calls a server-side Hub method by name and passes arguments.
document.getElementById("sendButton").addEventListener("click", function (event) {
    var user = document.getElementById("userInput").value;
    var message = document.getElementById("messageInput").value;
    connection.invoke("SendMessage", user, message).catch(function (err) {
        return console.error(err.toString());
    });
    event.preventDefault();
});